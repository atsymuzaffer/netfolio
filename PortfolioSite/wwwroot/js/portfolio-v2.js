(function () {
  'use strict';

  const reducedMotion = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // 1. Header scroll state & Scroll progress hairline
  const header = document.getElementById('siteHeader');
  const progress = document.getElementById('scrollProgress');
  const timelineRail = document.getElementById('timelineRail');
  const timeline = document.getElementById('careerTimeline');

  function updateScrollUI() {
    const y = window.scrollY || 0;
    if (header) header.classList.toggle('scrolled', y > 24);
    if (progress) {
      const max = document.documentElement.scrollHeight - window.innerHeight;
      const ratio = max > 0 ? Math.min(1, Math.max(0, y / max)) : 0;
      progress.style.transform = `scaleX(${ratio})`;
    }
    if (timeline && timelineRail) {
      const rect = timeline.getBoundingClientRect();
      const trigger = window.innerHeight * 0.65;
      const filled = Math.min(rect.height, Math.max(0, trigger - rect.top));
      timelineRail.style.height = `${filled}px`;
    }
  }
  window.addEventListener('scroll', updateScrollUI, { passive: true });
  updateScrollUI();

  // 2. Mobile drawer navigation
  const mobileToggle = document.getElementById('mobileMenuToggle');
  const mobileDrawer = document.getElementById('mobileDrawer');
  const mobileClose = document.getElementById('mobileDrawerClose');

  function setDrawer(open) {
    if (!mobileDrawer) return;
    mobileDrawer.classList.toggle('open', open);
    mobileDrawer.setAttribute('aria-hidden', open ? 'false' : 'true');
    mobileDrawer.inert = !open;
    if (mobileToggle) mobileToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    document.body.style.overflow = open ? 'hidden' : '';
  }

  if (mobileToggle) mobileToggle.addEventListener('click', () => setDrawer(true));
  if (mobileClose) mobileClose.addEventListener('click', () => setDrawer(false));
  if (mobileDrawer) {
    mobileDrawer.querySelectorAll('a').forEach(a => a.addEventListener('click', () => setDrawer(false)));
  }

  // 3. IntersectionObserver editorial reveals & timeline nodes
  const revealEls = document.querySelectorAll('.reveal, .timeline-item');
  if ('IntersectionObserver' in window && !reducedMotion) {
    const obs = new IntersectionObserver((entries, observer) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add('is-visible', 'in-view');
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });
    revealEls.forEach(el => obs.observe(el));
  } else {
    revealEls.forEach(el => el.classList.add('is-visible', 'in-view'));
  }

  // 4. Hero subtle architectural dot-grid canvas (mouse-reactive, pauses offscreen)
  const canvas = document.getElementById('heroCanvas');
  if (canvas && !reducedMotion && canvas.getContext) {
    const ctx = canvas.getContext('2d');
    let w = 0, h = 0, dpr = 1, animId = null, active = true;
    const pointer = { x: -999, y: -999, tx: -999, ty: -999 };
    const spacing = 48;

    function resize() {
      const rect = canvas.parentElement.getBoundingClientRect();
      w = rect.width;
      h = rect.height;
      dpr = Math.min(window.devicePixelRatio || 1, 2);
      canvas.width = Math.floor(w * dpr);
      canvas.height = Math.floor(h * dpr);
      canvas.style.width = `${w}px`;
      canvas.style.height = `${h}px`;
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    }

    function draw() {
      if (!active) return;
      pointer.x += (pointer.tx - pointer.x) * 0.08;
      pointer.y += (pointer.ty - pointer.y) * 0.08;

      ctx.clearRect(0, 0, w, h);

      const cols = Math.ceil(w / spacing) + 1;
      const rows = Math.ceil(h / spacing) + 1;

      for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
          const x = c * spacing;
          const y = r * spacing;
          const dx = x - pointer.x;
          const dy = y - pointer.y;
          const dist = Math.hypot(dx, dy);
          const near = Math.max(0, 1 - dist / 240);

          const ox = near > 0 ? (dx / (dist || 1)) * near * -6 : 0;
          const oy = near > 0 ? (dy / (dist || 1)) * near * -6 : 0;

          ctx.beginPath();
          ctx.arc(x + ox, y + oy, 1 + near * 1.4, 0, Math.PI * 2);
          ctx.fillStyle = near > 0.02
            ? `rgba(59, 130, 246, ${0.14 + near * 0.55})`
            : 'rgba(242, 244, 248, 0.09)';
          ctx.fill();
        }
      }

      if (pointer.x > -200) {
        const grad = ctx.createRadialGradient(pointer.x, pointer.y, 0, pointer.x, pointer.y, 260);
        grad.addColorStop(0, 'rgba(59, 130, 246, 0.08)');
        grad.addColorStop(1, 'rgba(59, 130, 246, 0)');
        ctx.fillStyle = grad;
        ctx.fillRect(0, 0, w, h);
      }

      animId = window.requestAnimationFrame(draw);
    }

    resize();
    window.addEventListener('resize', resize, { passive: true });
    canvas.parentElement.addEventListener('mousemove', e => {
      const rect = canvas.getBoundingClientRect();
      pointer.tx = e.clientX - rect.left;
      pointer.ty = e.clientY - rect.top;
    }, { passive: true });
    canvas.parentElement.addEventListener('mouseleave', () => {
      pointer.tx = -999;
      pointer.ty = -999;
    }, { passive: true });

    if ('IntersectionObserver' in window) {
      const heroObs = new IntersectionObserver(entries => {
        active = entries[0].isIntersecting;
        if (active && !animId) draw();
        if (!active && animId) {
          cancelAnimationFrame(animId);
          animId = null;
        }
      }, { threshold: 0.05 });
      heroObs.observe(canvas.parentElement);
    }
    draw();
  }

  // 5. Subtle 3D tilt on portrait frame
  const tiltFrame = document.querySelector('[data-tilt]');
  if (tiltFrame && !reducedMotion && window.matchMedia('(pointer: fine)').matches) {
    tiltFrame.addEventListener('mousemove', e => {
      const r = tiltFrame.getBoundingClientRect();
      const px = (e.clientX - r.left) / r.width - 0.5;
      const py = (e.clientY - r.top) / r.height - 0.5;
      tiltFrame.style.transform = `perspective(900px) rotateY(${px * 5}deg) rotateX(${py * -5}deg)`;
    }, { passive: true });
    tiltFrame.addEventListener('mouseleave', () => {
      tiltFrame.style.transform = 'perspective(900px) rotateY(0deg) rotateX(0deg)';
    });
  }

  // 6. Lightweight YouTube trailer facade (click-to-play, zero upfront YouTube payload)
  document.querySelectorAll('[data-yt-id]').forEach(el => {
    const activate = () => {
      const id = el.getAttribute('data-yt-id');
      if (!id || el.dataset.loaded === '1') return;
      el.dataset.loaded = '1';
      const iframe = document.createElement('iframe');
      iframe.src = `https://www.youtube-nocookie.com/embed/${encodeURIComponent(id)}?autoplay=1&rel=0&modestbranding=1`;
      iframe.title = el.getAttribute('data-yt-title') || 'Video trailer';
      iframe.allow = 'accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture';
      iframe.allowFullscreen = true;
      iframe.style.width = '100%';
      iframe.style.height = '100%';
      iframe.style.border = '0';
      el.innerHTML = '';
      el.appendChild(iframe);
    };
    el.addEventListener('click', activate);
    el.addEventListener('keydown', e => {
      if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault();
        activate();
      }
    });
  });

  // 7. Accessible Gallery Lightbox
  const galleryItems = Array.from(document.querySelectorAll('[data-lightbox-src]'));
  const lightbox = document.getElementById('lightbox');
  const lbImg = document.getElementById('lightboxImg');
  const lbCap = document.getElementById('lightboxCaption');
  const lbClose = document.getElementById('lightboxClose');
  const lbPrev = document.getElementById('lightboxPrev');
  const lbNext = document.getElementById('lightboxNext');
  let lbIndex = 0;

  function showLightbox(idx) {
    if (!lightbox || !galleryItems.length) return;
    lbIndex = (idx + galleryItems.length) % galleryItems.length;
    const item = galleryItems[lbIndex];
    lbImg.src = item.getAttribute('data-lightbox-src') || '';
    lbImg.alt = item.getAttribute('data-lightbox-caption') || '';
    lbCap.textContent = item.getAttribute('data-lightbox-caption') || '';
    lightbox.classList.add('open');
    document.body.style.overflow = 'hidden';
  }

  function closeLightbox() {
    if (!lightbox) return;
    lightbox.classList.remove('open');
    document.body.style.overflow = '';
  }

  galleryItems.forEach((item, i) => {
    item.addEventListener('click', () => showLightbox(i));
    item.addEventListener('keydown', e => {
      if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault();
        showLightbox(i);
      }
    });
  });

  if (lbClose) lbClose.addEventListener('click', closeLightbox);
  if (lbPrev) lbPrev.addEventListener('click', () => showLightbox(lbIndex - 1));
  if (lbNext) lbNext.addEventListener('click', () => showLightbox(lbIndex + 1));
  if (lightbox) {
    lightbox.addEventListener('click', e => {
      if (e.target === lightbox) closeLightbox();
    });
  }

  document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
      closeLightbox();
      setDrawer(false);
    }
    if (lightbox && lightbox.classList.contains('open')) {
      if (e.key === 'ArrowLeft') showLightbox(lbIndex - 1);
      if (e.key === 'ArrowRight') showLightbox(lbIndex + 1);
    }
  });

  // 8. Privacy-first outbound click beacons
  document.addEventListener('click', e => {
    const target = e.target.closest('[data-track]');
    if (!target) return;
    const eventType = target.getAttribute('data-track');
    const slug = target.getAttribute('data-track-slug') || null;
    const lang = document.documentElement.lang || 'tr';
    const payload = JSON.stringify({
      eventType,
      path: window.location.pathname,
      targetSlug: slug,
      lang
    });
    if (navigator.sendBeacon) {
      const blob = new Blob([payload], { type: 'application/json' });
      navigator.sendBeacon('/api/analytics/event', blob);
    } else {
      fetch('/api/analytics/event', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: payload,
        keepalive: true
      }).catch(() => {});
    }
  });

  // 9. Optional Analytics Consent Bar
  const consentBar = document.getElementById('consentBar');
  if (consentBar) {
    const existing = document.cookie.match(/(?:^|;\s*)analytics_consent=([^;]+)/);
    if (!existing) consentBar.hidden = false;
    const setConsent = val => {
      document.cookie = `analytics_consent=${val}; path=/; max-age=31536000; SameSite=Lax`;
      consentBar.hidden = true;
    };
    const accept = document.getElementById('consentAccept');
    const decline = document.getElementById('consentDecline');
    if (accept) accept.addEventListener('click', () => setConsent('granted'));
    if (decline) decline.addEventListener('click', () => setConsent('denied'));
  }
})();
