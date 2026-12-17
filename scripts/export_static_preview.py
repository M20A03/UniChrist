#!/usr/bin/env python3
"""Generate a clean static UI preview in unichrist-web/public/ from the canonical ASP.NET Core MVC server."""
import argparse
import os
import re
import shutil
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
WWWROOT = ROOT / "UniChristBackend" / "wwwroot"
PUBLIC_OUT = ROOT / "unichrist-web" / "public"

ROUTES = [
    ("/", "index.html"),
    ("/about", "about.html"),
    ("/about/history", "about/history.html"),
    ("/about/vision-mission", "about/vision-mission.html"),
    ("/about/leadership", "about/leadership.html"),
    ("/about/governance", "about/governance.html"),
    ("/about/accreditation", "about/accreditation.html"),
    ("/about/yeshwanthpur-campus", "about/yeshwanthpur-campus.html"),
    ("/academics", "academics.html"),
    ("/academics/schools", "academics/schools.html"),
    ("/academics/schools/sciences", "academics/schools/sciences.html"),
    ("/academics/schools/business-management", "academics/schools/business-management.html"),
    ("/academics/schools/commerce-finance", "academics/schools/commerce-finance.html"),
    ("/academics/schools/social-sciences", "academics/schools/social-sciences.html"),
    ("/academics/schools/humanities-performing-arts", "academics/schools/humanities-performing-arts.html"),
    ("/academics/schools/psychological-sciences-education", "academics/schools/psychological-sciences-education.html"),
    ("/academics/departments", "academics/departments.html"),
    ("/academics/departments/computer-science", "academics/departments/computer-science.html"),
    ("/academics/departments/data-science", "academics/departments/data-science.html"),
    ("/academics/departments/management-studies", "academics/departments/management-studies.html"),
    ("/academics/departments/commerce-finance", "academics/departments/commerce-finance.html"),
    ("/academics/departments/economics-humanities", "academics/departments/economics-humanities.html"),
    ("/academics/departments/psychology-education", "academics/departments/psychology-education.html"),
    ("/academics/programme/BCA", "academics/programme/BCA.html"),
    ("/academics/programme/BSCDS", "academics/programme/BSCDS.html"),
    ("/academics/programme/BBA", "academics/programme/BBA.html"),
    ("/academics/programme/BCOM", "academics/programme/BCOM.html"),
    ("/academics/programme/BA-ECON", "academics/programme/BA-ECON.html"),
    ("/academics/programme/BA-ENG", "academics/programme/BA-ENG.html"),
    ("/academics/programme/BSC-PSY", "academics/programme/BSC-PSY.html"),
    ("/academics/programme/MCA", "academics/programme/MCA.html"),
    ("/academics/programme/MSC-DS", "academics/programme/MSC-DS.html"),
    ("/academics/programme/MBA", "academics/programme/MBA.html"),
    ("/academics/programme/MCOM", "academics/programme/MCOM.html"),
    ("/academics/undergraduate", "academics/undergraduate.html"),
    ("/academics/postgraduate", "academics/postgraduate.html"),
    ("/academics/doctoral", "academics/doctoral.html"),
    ("/academics/programme-finder", "academics/programme-finder.html"),
    ("/academics/calendar", "academics/calendar.html"),
    ("/admissions", "admissions.html"),
    ("/admissions/process", "admissions/process.html"),
    ("/admissions/eligibility", "admissions/eligibility.html"),
    ("/admissions/fees", "admissions/fees.html"),
    ("/admissions/selection-process", "admissions/selection-process.html"),
    ("/admissions/faq", "admissions/faq.html"),
    ("/admissions/apply", "admissions/apply.html"),
    ("/admissions/enquiry", "admissions/enquiry.html"),
    ("/research", "research.html"),
    ("/research/areas", "research/areas.html"),
    ("/research/centres", "research/centres.html"),
    ("/research/centres/computing-data-systems", "research/centres/computing-data-systems.html"),
    ("/research/centres/quantitative-finance-analytics", "research/centres/quantitative-finance-analytics.html"),
    ("/research/centres/behavioural-social-inquiry", "research/centres/behavioural-social-inquiry.html"),
    ("/research/publications", "research/publications.html"),
    ("/research/innovation", "research/innovation.html"),
    ("/research/student-opportunities", "research/student-opportunities.html"),
    ("/research/doctoral", "research/doctoral.html"),
    ("/campus-life", "campus-life.html"),
    ("/campus-life/infrastructure", "campus-life/infrastructure.html"),
    ("/campus-life/library", "campus-life/library.html"),
    ("/campus-life/sports", "campus-life/sports.html"),
    ("/campus-life/clubs", "campus-life/clubs.html"),
    ("/campus-life/cultural-activities", "campus-life/cultural-activities.html"),
    ("/campus-life/student-support", "campus-life/student-support.html"),
    ("/campus-life/wellness", "campus-life/wellness.html"),
    ("/campus-life/dining", "campus-life/dining.html"),
    ("/campus-life/gallery", "campus-life/gallery.html"),
    ("/placements", "placements.html"),
    ("/placements/career-services", "placements/career-services.html"),
    ("/placements/recruitment", "placements/recruitment.html"),
    ("/placements/internships", "placements/internships.html"),
    ("/placements/training", "placements/training.html"),
    ("/placements/reports", "placements/reports.html"),
    ("/placements/student-opportunities", "placements/student-opportunities.html"),
    ("/news", "news.html"),
    ("/news/details/dbms-bca381-evaluation", "news/details/dbms-bca381-evaluation.html"),
    ("/news/details/smart-campus-services-launch", "news/details/smart-campus-services-launch.html"),
    ("/news/details/admissions-2026-cycle", "news/details/admissions-2026-cycle.html"),
    ("/events", "events.html"),
    ("/events/details/cubyc-fest-2027", "events/details/cubyc-fest-2027.html"),
    ("/events/details/lumina-2026", "events/details/lumina-2026.html"),
    ("/events/details/rotaract-installation-2026", "events/details/rotaract-installation-2026.html"),
    ("/events/details/aarambh-2026", "events/details/aarambh-2026.html"),
    ("/events/details/cubyc-spo-2026", "events/details/cubyc-spo-2026.html"),
    ("/events/details/samagra-valedictory-2026", "events/details/samagra-valedictory-2026.html"),
    ("/events/details/fractal-2026", "events/details/fractal-2026.html"),
    ("/events/details/vizerion-drive-2025", "events/details/vizerion-drive-2025.html"),
    ("/events/details/swo-orientation-2024", "events/details/swo-orientation-2024.html"),
    ("/events/details/finovate-capital-markets-2026", "events/details/finovate-capital-markets-2026.html"),
    ("/events/details/elevare-fireside-2026", "events/details/elevare-fireside-2026.html"),
    ("/events/details/stratix-leadership-2026", "events/details/stratix-leadership-2026.html"),
    ("/events/details/people-orientation-2026", "events/details/people-orientation-2026.html"),
    ("/events/details/byc-tech-symposium-2026", "events/details/byc-tech-symposium-2026.html"),
    ("/events/details/dbms-hackathon-2026", "events/details/dbms-hackathon-2026.html"),
    ("/events/details/darpan-cultural-evening", "events/details/darpan-cultural-evening.html"),
    ("/announcements", "announcements.html"),
    ("/contact", "contact.html"),
    ("/contact/directory", "contact/directory.html"),
    ("/contact/departments", "contact/departments.html"),
    ("/contact/directions", "contact/directions.html"),
    ("/contact/visit-campus", "contact/visit-campus.html"),
    ("/contact/enquiry", "contact/enquiry.html"),
    ("/search", "search.html"),
    ("/Home/Privacy", "Home/Privacy.html"),
    ("/Account/Login", "Account/Login.html"),
    ("/Home/NotFoundPage", "404.html"),
]

PREVIEW_BANNER = (
    '<div role="note" style="background:#0B2343;color:#F6F5F1;font-size:12px;'
    'padding:6px 16px;text-align:center;border-bottom:1px solid #C5A059;">'
    '<strong style="color:#C5A059;">STATIC UI PREVIEW</strong> — Rendered from the '
    'canonical ASP.NET Core 8.0 MVC application (UniChristBackend). '
    'Live MySQL authentication and ERP transactions require the .NET + MySQL server.'
    '</div>'
)


def fetch_html(base_url: str, route: str) -> str:
    url = f"{base_url.rstrip('/')}{route}"
    req = urllib.request.Request(url, headers={"User-Agent": "UniChrist-Static-Exporter/1.0"})
    try:
        with urllib.request.urlopen(req, timeout=15) as resp:
            return resp.read().decode("utf-8", errors="replace")
    except urllib.error.HTTPError as exc:
        if route == "/Home/NotFoundPage" and exc.code == 404:
            return exc.read().decode("utf-8", errors="replace")
        raise


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--base-url", default=os.environ.get("BASE_URL", "http://127.0.0.1:5000"))
    args = parser.parse_args()

    # The student preview is maintained separately from canonical MVC snapshots.
    # Never delete the complete public tree: it contains 22 authored student routes,
    # their CSS/JS and the credential-free Vercel entry.
    PUBLIC_OUT.mkdir(parents=True, exist_ok=True)

    for folder in ("css", "js", "images"):
        src = WWWROOT / folder
        if src.exists():
            shutil.copytree(src, PUBLIC_OUT / folder, dirs_exist_ok=True)

    dead_links = []
    token_leaks = []
    for route, rel_out in ROUTES:
        # Keep the intentionally credential-free static entry instead of exporting
        # the authenticated server's sign-in form onto a static host.
        if route == "/Account/Login":
            login_preview = PUBLIC_OUT / rel_out
            if not login_preview.exists():
                raise SystemExit("Credential-free workspace selector is missing; refusing to export a live login form.")
            existing = login_preview.read_text(encoding="utf-8")
            if "/preview/student/dashboard" not in existing or 'id="loginForm"' in existing:
                raise SystemExit("Unsafe workspace selector; refusing to export a live login form.")
            continue
        html = fetch_html(args.base_url, route)
        if route == "/":
            html = re.sub(r'<script[^>]*src="/js/unichrist-store\.js"[^>]*></script>\s*', "", html)
            html = html.replace("</head>", '<script src="/js/legacy-navigation.js"></script>\n</head>', 1)
            html = html.replace('class="byc-actions">', 'class="byc-actions"><a class="byc-secondary" href="/preview/student/dashboard">Student workspace →</a>', 1)
        html = re.sub(r'<input[^>]*name="__RequestVerificationToken"[^>]*>', '', html, flags=re.IGNORECASE)
        html = re.sub(r"<body([^>]*)>", r'<body\1 data-static-preview="true">\n' + PREVIEW_BANNER, html, count=1, flags=re.IGNORECASE)
        out_path = PUBLIC_OUT / rel_out
        out_path.parent.mkdir(parents=True, exist_ok=True)
        out_path.write_text(html, encoding="utf-8")
        if 'href="#"' in html:
            dead_links.append(rel_out)
        if '__RequestVerificationToken' in html:
            token_leaks.append(rel_out)

    if dead_links:
        raise SystemExit(f"Found href='#' dead links in exported static preview: {dead_links}")
    if token_leaks:
        raise SystemExit(f"Found __RequestVerificationToken in exported static preview: {token_leaks}")

    print(f"Exported {len(ROUTES)} canonical MVC pages + static assets to {PUBLIC_OUT} (0 dead href='#' links).")


if __name__ == "__main__":
    main()
