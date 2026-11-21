const sessions = [
      { number: 1, date: "25/09/2026", folder: "séance_1_25_09_26", programs: ["Program.cs"] },
      { number: 2, date: "02/10/2026", folder: "séance_2_02_10_26", programs: ["Program.cs"] },
      { number: 3, date: "09/10/2026", folder: "séance_3_09_10_26", programs: ["Program.cs"] },
      { number: 4, date: "16/10/2026", folder: "séance_4_16_10_26", programs: ["Program.cs"] },
      { number: 5, date: "06/11/2026", folder: "séance_5_06_11_26", programs: ["Program.cs", "Program_while.cs"] },
      { number: 6, date: "13/11/2026", folder: "séance_6_13_11_26", programs: ["Program.cs", "Program_boucles.cs"] },
      { number: 7, date: "20/11/2026", folder: "séance_7_20_11_26", programs: ["Program.cs"] }
    ];

    const nav = document.getElementById("session-nav");
    const sessionList = document.getElementById("sessions");
    const loadNotice = document.getElementById("load-notice");

    function escapeHTML(value) {
      return value.replace(/[&<>"']/g, character => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
      })[character]);
    }

    function renderInline(value) {
      let text = escapeHTML(value);
      text = text.replace(/\[([^\]]+)\]\((https?:\/\/[^)\s]+)\)/g,
        '<a href="$2" target="_blank" rel="noopener noreferrer">$1</a>');
      text = text.replace(/`([^`]+)`/g, "<code>$1</code>");
      text = text.replace(/\*\*([^*]+)\*\*/g, "<strong>$1</strong>");
      text = text.replace(/\*([^*]+)\*/g, "<em>$1</em>");
      return text;
    }

    function renderMarkdown(markdown) {
      const lines = markdown.replace(/\r\n?/g, "\n").split("\n");
      const blocks = [];
      let index = 0;

      while (index < lines.length) {
        const line = lines[index];
        if (!line.trim()) {
          index++;
          continue;
        }

        if (/^\s*```/.test(line)) {
          index++;
          const code = [];
          while (index < lines.length && !/^\s*```/.test(lines[index])) code.push(lines[index++]);
          if (index < lines.length) index++;
          blocks.push("<pre><code>" + escapeHTML(code.join("\n")) + "</code></pre>");
          continue;
        }

        const imageSource = line.match(/\bsrc\s*=\s*["'](https:\/\/[^"']+)["']/i);
        if (/^\s*<img\b/i.test(line) && imageSource) {
          const alt = line.match(/\balt\s*=\s*["']([^"']*)["']/i);
          blocks.push('<p><img src="' + escapeHTML(imageSource[1]) + '" alt="' +
            escapeHTML(alt ? alt[1] : "") + '" loading="lazy"></p>');
          index++;
          continue;
        }

        const heading = line.match(/^\s*(#{1,6})\s+(.+?)\s*#*\s*$/);
        if (heading) {
          const level = heading[1].length;
          blocks.push("<h" + level + ">" + renderInline(heading[2]) + "</h" + level + ">");
          index++;
          continue;
        }

        if (/^\s*(---+|___+|\*\*\*+)\s*$/.test(line)) {
          blocks.push("<hr>");
          index++;
          continue;
        }

        if (/^\s*\|?.+\|.+\|?\s*$/.test(line) &&
            index + 1 < lines.length &&
            /^\s*\|?[\s:-]+\|[\s|:-]+\|?\s*$/.test(lines[index + 1])) {
          const cells = row => row.trim().replace(/^\||\|$/g, "").split("|").map(cell => cell.trim());
          const headers = cells(line);
          index += 2;
          const rows = [];
          while (index < lines.length && /^\s*\|/.test(lines[index])) rows.push(cells(lines[index++]));
          blocks.push("<table><thead><tr>" +
            headers.map(cell => "<th>" + renderInline(cell) + "</th>").join("") +
            "</tr></thead><tbody>" +
            rows.map(row => "<tr>" + headers.map((_, cellIndex) =>
              "<td>" + renderInline(row[cellIndex] || "") + "</td>").join("") + "</tr>").join("") +
            "</tbody></table>");
          continue;
        }

        if (/^\s*[-*]\s+/.test(line)) {
          const items = [];
          while (index < lines.length && /^\s*[-*]\s+/.test(lines[index])) {
            items.push("<li>" + renderInline(lines[index++].replace(/^\s*[-*]\s+/, "")) + "</li>");
          }
          blocks.push("<ul>" + items.join("") + "</ul>");
          continue;
        }

        if (/^\s*\d+\.\s+/.test(line)) {
          const items = [];
          while (index < lines.length && /^\s*\d+\.\s+/.test(lines[index])) {
            items.push("<li>" + renderInline(lines[index++].replace(/^\s*\d+\.\s+/, "")) + "</li>");
          }
          blocks.push("<ol>" + items.join("") + "</ol>");
          continue;
        }

        if (/^\s*>\s?/.test(line)) {
          const quote = [];
          while (index < lines.length && /^\s*>\s?/.test(lines[index])) {
            quote.push(renderInline(lines[index++].replace(/^\s*>\s?/, "")));
          }
          blocks.push("<blockquote><p>" + quote.join("<br>") + "</p></blockquote>");
          continue;
        }

        const paragraph = [line.trim()];
        index++;
        while (index < lines.length && lines[index].trim() &&
          !/^\s*(#{1,6}\s|```|[-*]\s+|\d+\.\s+|>\s?|---+|\|)/.test(lines[index])) {
          paragraph.push(lines[index++].trim());
        }
        blocks.push("<p>" + renderInline(paragraph.join(" ")) + "</p>");
      }

      return blocks.join("\n");
    }

    function showLoadError(container, filePath, error) {
      const message = document.createElement("p");
      message.className = "load-error";
      message.textContent = "Impossible de charger " + filePath + " : " + error.message;
      container.appendChild(message);
      loadNotice.classList.add("visible");
      loadNotice.textContent = location.protocol === "file:"
        ? "Le navigateur bloque la lecture des fichiers quand index.html est ouvert directement. Ouvre le dossier avec l’extension Live Server de VS Code, puis recharge la page."
        : "Certains fichiers n’ont pas pu être chargés. Vérifie que le site est servi depuis la racine du dépôt.";
    }

    async function loadText(filePath) {
      const response = await fetch(filePath);
      if (!response.ok) throw new Error("réponse HTTP " + response.status);
      return response.text();
    }

    function createSessionCard(session) {
      const id = "seance-" + session.number;
      const card = document.createElement("article");
      card.className = "session-card";
      card.id = id;
      card.innerHTML =
        '<div class="session-heading">' +
          '<div><span class="session-number">Séance ' + session.number + '</span>' +
          '<h2>Contenu du cours</h2></div>' +
          '<time class="session-date" datetime="2026-' + session.date.slice(3, 5) + '-' +
            session.date.slice(0, 2) + '">' + session.date + '</time>' +
        '</div>' +
        '<div class="session-content">' +
          '<section><h3 class="content-label">Compte rendu</h3>' +
            '<div class="readme-content loading">Chargement du README…</div></section>' +
          '<section><h3 class="content-label">Programmes C#</h3>' +
            '<div class="program-list"></div></section>' +
        '</div>';

      const readme = card.querySelector(".readme-content");
      const programList = card.querySelector(".program-list");
      const readmePath = session.folder + "/README.md";

      loadText(readmePath).then(markdown => {
        readme.classList.remove("loading");
        readme.innerHTML = renderMarkdown(markdown);
      }).catch(error => {
        readme.classList.remove("loading");
        readme.textContent = "";
        showLoadError(readme, readmePath, error);
      });

      session.programs.forEach(fileName => {
        const filePath = session.folder + "/" + fileName;
        const details = document.createElement("details");
        details.className = "program";
        details.innerHTML =
          '<summary><span class="program-name">' + escapeHTML(fileName) + '</span></summary>' +
          '<a class="program-link" href="' + encodeURI(filePath) + '" download>Télécharger le fichier source</a>' +
          '<pre class="loading"><code>Chargement du programme…</code></pre>';
        const code = details.querySelector("code");
        const pre = details.querySelector("pre");
        loadText(filePath).then(source => {
          pre.classList.remove("loading");
          code.textContent = source;
        }).catch(error => {
          pre.classList.remove("loading");
          code.textContent = "";
          showLoadError(details, filePath, error);
        });
        programList.appendChild(details);
      });

      return card;
    }

    sessions.forEach(session => {
      const link = document.createElement("a");
      link.href = "#seance-" + session.number;
      link.textContent = "Séance " + session.number;
      nav.appendChild(link);
      sessionList.appendChild(createSessionCard(session));
    });
