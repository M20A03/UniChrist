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
    ("/admissions", "admissions.html"),
    ("/admissions/process", "admissions/process.html"),
    ("/admissions/eligibility", "admissions/eligibility.html"),
    ("/admissions/fees", "admissions/fees.html"),
    ("/admissions/selection-process", "admissions/selection-process.html"),
    ("/admissions/faq", "admissions/faq.html"),
    ("/admissions/apply", "admissions/apply.html"),
    ("/research", "research.html"),
    ("/campus-life", "campus-life.html"),
    ("/placements", "placements.html"),
    ("/news", "news.html"),
    ("/news/details/dbms-bca381-evaluation", "news/details/dbms-bca381-evaluation.html"),
    ("/news/details/smart-campus-services-launch", "news/details/smart-campus-services-launch.html"),
    ("/news/details/admissions-2026-cycle", "news/details/admissions-2026-cycle.html"),
    ("/events", "events.html"),
    ("/events/details/byc-tech-symposium-2026", "events/details/byc-tech-symposium-2026.html"),
    ("/events/details/dbms-hackathon-2026", "events/details/dbms-hackathon-2026.html"),
    ("/events/details/darpan-cultural-evening", "events/details/darpan-cultural-evening.html"),
    ("/announcements", "announcements.html"),
    ("/contact", "contact.html"),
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
    parser.add_argument("--base-url", default="http://127.0.0.1:5000")
    args = parser.parse_args()

    if PUBLIC_OUT.exists():
        shutil.rmtree(PUBLIC_OUT)
    PUBLIC_OUT.mkdir(parents=True, exist_ok=True)

    for folder in ("css", "js", "images"):
        src = WWWROOT / folder
        if src.exists():
            shutil.copytree(src, PUBLIC_OUT / folder, dirs_exist_ok=True)

    dead_links = []
    token_leaks = []
    for route, rel_out in ROUTES:
        html = fetch_html(args.base_url, route)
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
