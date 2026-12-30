    /**
     * Copies text to clipboard using document.execCommand for iframe compatibility,
     * and briefly animates the button label to "Copied!".
     */
    function copyText(text, buttonEl) {
      const textarea = document.createElement('textarea');
      textarea.value = text;
      textarea.setAttribute('readonly', '');
      textarea.style.position = 'fixed';
      textarea.style.opacity = '0';
      document.body.appendChild(textarea);
      textarea.select();

      try {
        document.execCommand('copy');
        const original = buttonEl.textContent;
        buttonEl.textContent = 'Copied!';
        buttonEl.classList.add('copied');

        setTimeout(() => {
          buttonEl.textContent = original;
          buttonEl.classList.remove('copied');
        }, 1600);
      } catch (err) {
        console.error('Copy failed:', err);
      } finally {
        document.body.removeChild(textarea);
      }
    }

    // Switcher tabs for the Windows 11 app frame (Live Animation / Specs / Install)
    (function initFrameTabs() {
      const tabs = Array.from(document.querySelectorAll('.frame-tab'));
      const panels = {
        animation: document.getElementById('frame-panel-animation'),
        specs: document.getElementById('frame-panel-specs'),
        install: document.getElementById('frame-panel-install')
      };

      tabs.forEach((tab) => {
        tab.addEventListener('click', () => {
          const key = tab.dataset.frameTab;

          tabs.forEach((btn) => {
            const active = btn === tab;
            btn.setAttribute('aria-selected', String(active));
            btn.className = 'frame-tab';
          });

          Object.entries(panels).forEach(([panelKey, el]) => {
            if (!el) return;
            el.classList.toggle('hidden', panelKey !== key);
          });
        });
      });
    })();

    // Ghostty-inspired looping 3D-projected ASCII frost crystal / snowflake animation
    (function initAsciiFrost() {
      const pre = document.getElementById('ascii-canvas');
      const toggleBtn = document.getElementById('ascii-toggle-btn');
      const toggleLabel = document.getElementById('ascii-toggle-label');
      const statusDot = document.getElementById('ascii-status-dot');
      if (!pre) return;

      const W = 58;
      const H = 22;
      const RAMP = ' .·:+*#%@';
      const prefersReduced = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

      let running = !prefersReduced;
      let t = 0.65;
      let rafId = null;

      function syncButtonUI() {
        if (!toggleLabel || !statusDot) return;
        toggleLabel.textContent = running ? 'Pause' : 'Play';
        statusDot.className = running
          ? 'status-dot-active'
          : 'status-dot-inactive';
      }

      // Generate sample 3D points for a 6-armed frost crystal + delicate side barbs + inner ring
      const points = [];
      const arms = 6;
      for (let a = 0; a < arms; a++) {
        const baseAngle = (a * Math.PI * 2) / arms;
        // Main radial spine
        for (let r = 0.14; r <= 1.0; r += 0.045) {
          points.push([Math.cos(baseAngle) * r, Math.sin(baseAngle) * r, 0, 1.0 - r * 0.2]);
          // Subtle crystalline thickness
          points.push([Math.cos(baseAngle) * r, Math.sin(baseAngle) * r, 0.045, 0.7]);
          points.push([Math.cos(baseAngle) * r, Math.sin(baseAngle) * r, -0.045, 0.7]);
        }
        // V-shaped crystal barbs along each arm
        [0.42, 0.68, 0.86].forEach((branchR, idx) => {
          const branchLen = idx === 1 ? 0.30 : 0.20;
          [-1, 1].forEach((side) => {
            const branchAngle = baseAngle + side * (Math.PI / 3.1);
            for (let b = 0.04; b <= branchLen; b += 0.048) {
              const px = Math.cos(baseAngle) * branchR + Math.cos(branchAngle) * b;
              const py = Math.sin(baseAngle) * branchR + Math.sin(branchAngle) * b;
              points.push([px, py, 0, 0.85]);
            }
          });
        });
      }

      // Inner hexagonal frost halo
      for (let i = 0; i < arms; i++) {
        const a0 = (i * Math.PI * 2) / arms;
        const a1 = ((i + 1) * Math.PI * 2) / arms;
        const r = 0.28;
        for (let s = 0; s <= 1; s += 0.18) {
          points.push([
            Math.cos(a0) * r * (1 - s) + Math.cos(a1) * r * s,
            Math.sin(a0) * r * (1 - s) + Math.sin(a1) * r * s,
            0.03 * Math.sin(s * Math.PI),
            0.9
          ]);
        }
      }

      function renderFrame(time) {
        const buffer = new Float32Array(W * H);
        const zBuf = new Float32Array(W * H).fill(-99);

        const rotY = time * 0.75;
        const rotX = Math.sin(time * 0.48) * 0.46;
        const floatY = Math.sin(time * 0.9) * 0.06;

        const cosY = Math.cos(rotY);
        const sinY = Math.sin(rotY);
        const cosX = Math.cos(rotX);
        const sinX = Math.sin(rotX);

        for (let i = 0; i < points.length; i++) {
          const [px, py, pz, weight] = points[i];

          // Rotate around Y then X
          const x1 = px * cosY - pz * sinY;
          const z1 = px * sinY + pz * cosY;
          const y2 = py * cosX - z1 * sinX + floatY;
          const z2 = py * sinX + z1 * cosX;

          const perspective = 2.6 / (2.9 + z2);
          const sx = Math.round(W / 2 + x1 * perspective * 19);
          const sy = Math.round(H / 2 + y2 * perspective * 9.5);

          if (sx >= 0 && sx < W && sy >= 0 && sy < H) {
            const idx = sy * W + sx;
            const depthShade = Math.max(0.18, Math.min(1.0, (1.15 - z2) * 0.62));
            const shimmer = 0.85 + 0.15 * Math.sin(time * 3.0 + px * 6 + py * 6);
            const lum = depthShade * weight * shimmer;
            if (z2 > zBuf[idx] || lum > buffer[idx]) {
              zBuf[idx] = z2;
              buffer[idx] = Math.min(1.0, lum);
            }
          }
        }

        let out = '';
        for (let y = 0; y < H; y++) {
          for (let x = 0; x < W; x++) {
            const v = buffer[y * W + x];
            const charIdx = Math.min(RAMP.length - 1, Math.floor(v * (RAMP.length - 1)));
            out += v > 0.06 ? RAMP[charIdx] : ' ';
          }
          if (y < H - 1) out += '\n';
        }
        pre.textContent = out;
      }

      function loop() {
        if (!running) return;
        t += 0.022;
        renderFrame(t);
        rafId = requestAnimationFrame(loop);
      }

      if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
          running = !running;
          syncButtonUI();
          if (running) {
            loop();
          } else if (rafId) {
            cancelAnimationFrame(rafId);
          }
        });
      }

      syncButtonUI();
      renderFrame(t);
      if (running) loop();
    })();