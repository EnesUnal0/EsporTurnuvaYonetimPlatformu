namespace Espor_Turnuva_Yönetim_Platformu.Services.Implementations
{
    public class AnnouncementService : IAnnouncementService
    {
        private const int PageSize = 6;

        private readonly IRepository<Announcement> _announcements;

        public AnnouncementService(IRepository<Announcement> announcements)
        {
            _announcements = announcements;
        }

        // ---------- PUBLIC ----------

        public async Task<PagedResult<AnnouncementViewModel>> GetListAsync(int page)
        {
            return await ToViewModel(PublishedQuery()
                    .OrderByDescending(a => a.CreatedAt))
                .ToPagedResultAsync(page, PageSize);
        }

        public async Task<List<AnnouncementViewModel>> GetLatestAsync(
            int count, int? tournamentId)
        {
            var query = PublishedQuery();

            if (tournamentId != null)
            {
                query = query.Where(a => a.TournamentId == tournamentId);
            }

            return await ToViewModel(query
                    .OrderByDescending(a => a.CreatedAt)
                    .Take(count))
                .ToListAsync();
        }

        public async Task<AnnouncementViewModel?> GetPublishedAsync(int id)
        {
            return await ToViewModel(PublishedQuery().Where(a => a.Id == id))
                .FirstOrDefaultAsync();
        }

        // ---------- ADMIN ----------

        public async Task<DataTableResponse> GetTableAsync(DataTableRequest request)
        {
            var query = _announcements.Query().AsNoTracking();
            int total = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(a => a.Title.Contains(search));
            }

            int filtered = await query.CountAsync();

            query = request.OrderColumn switch
            {
                "title" => query.SortBy(a => a.Title, request.Descending),
                "isPublished" => query.SortBy(a => a.IsPublished, request.Descending),
                _ => query.SortBy(a => a.CreatedAt, request.Descending)
            };

            var rows = await query
                .Skip(request.Skip)
                .Take(request.Take)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    TournamentName = a.Tournament != null ? a.Tournament.Name : "Genel",
                    a.CreatedAt,
                    a.IsPublished
                })
                .ToListAsync();

            return new DataTableResponse
            {
                Draw = request.Draw,
                RecordsTotal = total,
                RecordsFiltered = filtered,
                Data = rows.Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.TournamentName,
                    CreatedAt = TurkeyTime.FromUtc(a.CreatedAt).ToString("dd.MM.yyyy HH:mm"),
                    a.IsPublished
                })
            };
        }

        public async Task<AnnouncementFormViewModel?> GetFormAsync(int id)
        {
            var announcement = await _announcements.GetByIdAsync(id);

            if (announcement == null)
                return null;

            return new AnnouncementFormViewModel
            {
                Id = announcement.Id,
                Title = announcement.Title,
                Content = announcement.Content,
                TournamentId = announcement.TournamentId,
                IsPublished = announcement.IsPublished
            };
        }

        public async Task<ServiceResult> CreateAsync(
            AnnouncementFormViewModel model, string userId)
        {
            var announcement = new Announcement
            {
                AuthorUserId = userId,
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                TournamentId = model.TournamentId,
                IsPublished = model.IsPublished
            };

            await _announcements.AddAsync(announcement);
            await _announcements.SaveChangesAsync();

            return ServiceResult.Ok("Duyuru eklendi.", announcement.Id);
        }

        public async Task<ServiceResult> UpdateAsync(AnnouncementFormViewModel model)
        {
            var announcement = await _announcements.GetByIdAsync(model.Id);

            if (announcement == null)
                return ServiceResult.Fail("Duyuru bulunamadı.");

            announcement.Title = model.Title.Trim();
            announcement.Content = model.Content.Trim();
            announcement.TournamentId = model.TournamentId;
            announcement.IsPublished = model.IsPublished;

            await _announcements.SaveChangesAsync();

            return ServiceResult.Ok("Duyuru güncellendi.", announcement.Id);
        }

        public async Task<ServiceResult> TogglePublishAsync(int id)
        {
            var announcement = await _announcements.GetByIdAsync(id);

            if (announcement == null)
                return ServiceResult.Fail("Duyuru bulunamadı.");

            announcement.IsPublished = !announcement.IsPublished;
            await _announcements.SaveChangesAsync();

            return ServiceResult.Ok(announcement.IsPublished
                ? "Duyuru yayınlandı."
                : "Duyuru yayından kaldırıldı.");
        }

        public async Task<ServiceResult> DeleteAsync(int id)
        {
            var announcement = await _announcements.GetByIdAsync(id);

            if (announcement == null)
                return ServiceResult.Fail("Duyuru bulunamadı.");

            _announcements.Remove(announcement);
            await _announcements.SaveChangesAsync();

            return ServiceResult.Ok("Duyuru silindi.");
        }

        // Taslak turnuvaya bağlı duyurular da ziyaretçiye gösterilmez
        private IQueryable<Announcement> PublishedQuery()
        {
            return _announcements.Query()
                .AsNoTracking()
                .Where(a => a.IsPublished
                    && (a.Tournament == null
                        || a.Tournament.Status != TournamentStatus.Draft));
        }

        private static IQueryable<AnnouncementViewModel> ToViewModel(
            IQueryable<Announcement> query)
        {
            return query.Select(a => new AnnouncementViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Content = a.Content,
                CreatedAt = a.CreatedAt,
                TournamentId = a.TournamentId,
                TournamentName = a.Tournament != null ? a.Tournament.Name : null
            });
        }
    }
}
