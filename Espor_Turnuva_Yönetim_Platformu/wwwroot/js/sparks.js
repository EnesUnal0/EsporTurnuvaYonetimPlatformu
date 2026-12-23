// Arka planda aşağıdan yukarı süzülen irili ufaklı kıvılcımlar.
// Şekilleri <canvas id="sparks"> üzerine çizer, sayfa içeriğine dokunmaz.
(function () {
    const canvas = document.getElementById('sparks');

    if (!canvas) {
        return;
    }

    const context = canvas.getContext('2d');
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    const frameTime = 30; // Milisaniye. Saniyede en fazla ~33 kare çizilir

    let width = 0;
    let height = 0;
    let sparks = [];
    let colors = {};
    let time = 0;
    let lastFrame = 0;

    function random(min, max) {
        return min + Math.random() * (max - min);
    }

    // Renkler temaya göre brand.css'ten okunur
    function readColors() {
        const style = getComputedStyle(document.documentElement);

        colors = {
            tone1: style.getPropertyValue('--tone-1').trim(),
            tone2: style.getPropertyValue('--tone-2').trim(),
            hot: style.getPropertyValue('--kor').trim()
        };
    }

    // anywhere true ise ekranın rastgele yerinde, değilse alt kenarda doğar
    function createSpark(anywhere) {
        // Üs aldığımız için çoğu küçük, az sayıda büyük kıvılcım oluşur
        const size = 3 + Math.pow(Math.random(), 2.6) * 30;
        const isHot = size < 13 && Math.random() < 0.3;

        return {
            x: random(0, width),
            y: anywhere ? random(0, height) : height + 40,
            size: size,
            speed: 12 + size * 1.1 + random(0, 10), // Büyükler daha hızlı: derinlik hissi
            sway: random(0, 6.3),
            swaySpeed: random(0.3, 0.8),
            spin: size < 16 ? random(0.5, 1.3) : 0, // Yalnızca küçükler döner
            color: isHot ? 'hot' : (Math.random() < 0.5 ? 'tone1' : 'tone2')
        };
    }

    // Turuncular yazıların arkasında soluklaşır, sayfa kenarında canlıdır
    function getEdgeStrength(x) {
        const contentHalf = Math.min(660, width * 0.44);
        const distance = Math.abs(x - width / 2) - contentHalf;

        return 0.42 + 0.58 * Math.min(1, Math.max(0, distance / 60));
    }

    function drawSpark(spark) {
        const fadeTop = Math.min(1, Math.max(0, (spark.y + 20) / (height * 0.25)));
        const fadeBottom = Math.min(1, (height + 40 - spark.y) / 120);
        const strength = spark.color === 'hot' ? 0.95 * getEdgeStrength(spark.x) : 1;

        // Genişliği daraltıp genişletmek dönüyormuş izlenimi verir
        const turn = spark.spin
            ? 0.35 + 0.65 * Math.abs(Math.cos(time * spark.spin + spark.sway))
            : 1;
        const halfWidth = spark.size * turn;

        context.globalAlpha = Math.max(0, fadeTop * fadeBottom * strength);
        context.fillStyle = colors[spark.color];
        context.beginPath();
        context.moveTo(spark.x, spark.y - spark.size);
        context.lineTo(spark.x + halfWidth, spark.y);
        context.lineTo(spark.x, spark.y + spark.size);
        context.lineTo(spark.x - halfWidth, spark.y);
        context.fill();
    }

    function draw() {
        context.clearRect(0, 0, width, height);
        sparks.forEach(drawSpark);
    }

    function move(seconds) {
        time += seconds;

        sparks.forEach(function (spark, index) {
            spark.y -= spark.speed * seconds;
            spark.sway += spark.swaySpeed * seconds;
            spark.x += Math.sin(spark.sway) * 8 * seconds;

            // Yukarıdan çıkan kıvılcımın yerine aşağıda yenisi doğar
            if (spark.y < -40) {
                sparks[index] = createSpark(false);
            }
        });
    }

    function resize() {
        // Telefonda adres çubuğu gizlenince yalnızca yükseklik değişir,
        // kıvılcımları o durumda baştan oluşturma
        const widthChanged = width !== window.innerWidth;
        const ratio = Math.min(2, window.devicePixelRatio || 1);

        width = window.innerWidth;
        height = window.innerHeight;
        canvas.width = width * ratio;
        canvas.height = height * ratio;
        context.setTransform(ratio, 0, 0, ratio, 0, 0);

        if (widthChanged) {
            const count = Math.round(width * height / 15000);
            sparks = Array.from({ length: count }, function () {
                return createSpark(true);
            });
        }

        draw();
    }

    function animate(now) {
        requestAnimationFrame(animate);

        // Hareketi kapatan kullanıcıda kıvılcımlar sabit durur
        if (reducedMotion.matches || now - lastFrame < frameTime) {
            return;
        }

        // Sekme uzun süre arkada kaldıysa kıvılcımlar birden zıplamasın
        const seconds = Math.min(0.06, (now - lastFrame) / 1000);
        lastFrame = now;

        move(seconds);
        draw();
    }

    readColors();
    resize();
    window.addEventListener('resize', resize);

    // Tema değişince renkleri yeniden oku
    new MutationObserver(function () {
        readColors();
        draw();
    }).observe(document.documentElement, {
        attributes: true,
        attributeFilter: ['data-bs-theme']
    });

    requestAnimationFrame(animate);
})();
