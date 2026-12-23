namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class GameService : IGameService
    {
        private readonly IRepository<Game> _games;
        private readonly IFileService _files;

        public GameService(IRepository<Game> games, IFileService files)
        {
            _games = games;
            _files = files;
        }

        public async Task<DataTableResponse> GetTableAsync(
            DataTableRequest request, bool? isActive)
        {
            var query = _games.Query().AsNoTracking();
            int total = await query.CountAsync();

            if (isActive != null)
            {
                query = query.Where(g => g.IsActive == isActive);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(g => g.Name.Contains(search));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "teamCount" => query.SortBy(g => g.Teams.Count, request.Descending),
                "tournamentCount" => query.SortBy(g => g.Tournaments.Count, request.Descending),
                "isActive" => query.SortBy(g => g.IsActive, request.Descending),
                _ => query.SortBy(g => g.Name, request.Descending)
            };

            var rows = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.IsActive,
                    TeamCount = g.Teams.Count,
                    TournamentCount = g.Tournaments.Count
                })
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows
            };
        }

        public async Task<List<SelectListItem>> GetSelectListAsync(bool onlyActive)
        {
            return await _games.Query()
                .Where(g => !onlyActive || g.IsActive)
                .OrderBy(g => g.Name)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
                .ToListAsync();
        }

        public async Task<GameDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await _games.Query()
                .Where(g => g.Id == id)
                .Select(g => new GameDetailsViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    ImageUrl = g.ImageUrl,
                    IsActive = g.IsActive,
                    TeamCount = g.Teams.Count,
                    TournamentCount = g.Tournaments.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<GameFormViewModel?> GetFormAsync(int id)
        {
            var game = await _games.GetByIdAsync(id);

            if (game == null)
                return null;

            return new GameFormViewModel
            {
                Id = game.Id,
                Name = game.Name,
                Description = game.Description,
                CurrentImageUrl = game.ImageUrl,
                IsActive = game.IsActive
            };
        }

        public async Task<ServiceResult> CreateAsync(GameFormViewModel model)
        {
            var error = await CheckAsync(model);

            if (error != null)
                return ServiceResult.Fail(error);

            var game = new Game
            {
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                IsActive = model.IsActive
            };

            if (model.ImageFile != null)
            {
                game.ImageUrl = await _files.SaveImageAsync(model.ImageFile, "games");
            }

            await _games.AddAsync(game);
            await _games.SaveChangesAsync();

            return ServiceResult.Ok("Oyun eklendi.", game.Id);
        }

        public async Task<ServiceResult> UpdateAsync(GameFormViewModel model)
        {
            var game = await _games.GetByIdAsync(model.Id);

            if (game == null)
                return ServiceResult.Fail("Oyun bulunamadı.");

            var error = await CheckAsync(model);

            if (error != null)
                return ServiceResult.Fail(error);

            var oldImage = game.ImageUrl;

            game.Name = model.Name.Trim();
            game.Description = model.Description?.Trim();
            game.IsActive = model.IsActive;

            if (model.ImageFile != null)
            {
                game.ImageUrl = await _files.SaveImageAsync(model.ImageFile, "games");
            }

            await _games.SaveChangesAsync();

            // Kayıt başarılı olduktan sonra eski görseli temizle
            if (model.ImageFile != null)
            {
                _files.DeleteImage(oldImage);
            }

            return ServiceResult.Ok("Oyun güncellendi.", game.Id);
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var game = await _games.GetByIdAsync(id);

            if (game == null)
                return ServiceResult.Fail("Oyun bulunamadı.");

            bool isUsed = await _games.Query()
                .AnyAsync(g => g.Id == id && (g.Teams.Any() || g.Tournaments.Any()));

            // Takımı veya turnuvası olan oyunu silmek veri bütünlüğünü bozar.
            // Böyle bir oyunu silmek yerine pasif yapıyoruz.
            if (isUsed)
            {
                game.IsActive = false;
                await _games.SaveChangesAsync();

                return ServiceResult.Ok(
                    "Oyuna bağlı takım veya turnuva olduğu için silinmedi, pasif yapıldı.");
            }

            _games.Remove(game);
            await _games.SaveChangesAsync();
            _files.DeleteImage(game.ImageUrl);

            return ServiceResult.Ok("Oyun silindi.");
        }

        private async Task<string?> CheckAsync(GameFormViewModel model)
        {
            var name = model.Name.Trim();

            if (await _games.Query().AnyAsync(g => g.Name == name && g.Id != model.Id))
                return "Bu isimde bir oyun zaten var.";

            return model.ImageFile == null
                ? null
                : await _files.ValidateImageAsync(model.ImageFile);
        }
    }
}
