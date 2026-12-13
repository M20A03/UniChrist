namespace UniChristBackend.Models
{
    public record SchoolInfo(string Slug, string Code, string Name, string Block, string Summary, string[] Programmes);

    public record DepartmentInfo(
        string Slug,
        string Name,
        string SchoolSlug,
        string SchoolName,
        string BlockAndFloor,
        string ContactEmail,
        string Overview,
        string[] Facilities,
        string[] ProgrammeCodes);

    public record ProgrammeInfo(
        string Code,
        string Name,
        string Level,
        string SchoolSlug,
        string SchoolName,
        string Department,
        string Duration,
        string Overview,
        string Eligibility,
        string[] Curriculum,
        string[] Outcomes,
        string[] Careers,
        string IndicativeFee);

    public record NewsArticleInfo(string Slug, string Category, string Date, string Title, string Excerpt, string Body, string Image);

    public record CampusEventInfo(string Slug, string Category, string Date, string Time, string Venue, string Organizer, string Title, string Description, string Source = "", string Status = "", string SecondarySource = "");

    public record ResearchCentreInfo(string Slug, string Name, string Block, string Focus, string Summary, string[] Facilities, string[] StudentTracks);

    public record TopicPageInfo(string Slug, string Category, string Title, string Subtitle, string Summary, string[] Highlights, string PrimaryLinkText, string PrimaryLinkUrl);

    public static class PublicCatalogData
    {
        public static readonly List<SchoolInfo> Schools = new()
        {
            new("sciences", "SCI", "School of Sciences", "Block B",
                "Offers computing, data science, mathematics, and statistics programmes anchored in laboratory practicums and applied research.",
                new[] { "BCA", "BSCDS", "MCA", "MSC-DS" }),
            new("business-management", "SBM", "School of Business and Management", "Block A",
                "Prepares ethical business leaders through specializations in Finance, Marketing Analytics, Strategy, and International Business.",
                new[] { "BBA", "MBA" }),
            new("commerce-finance", "SCFA", "School of Commerce, Finance and Accountancy", "Block A",
                "Integrates honours commerce curricula with corporate finance, international accountancy, and analytics.",
                new[] { "BCOM", "MCOM" }),
            new("social-sciences", "SSS", "School of Social Sciences", "Block C",
                "Examines economics, public policy, and societal transformation through quantitative and qualitative inquiry.",
                new[] { "BA-ECON" }),
            new("humanities-performing-arts", "SHPA", "School of Humanities and Performing Arts", "Block C",
                "Cultivates critical communication, media studies, English, and cultural scholarship.",
                new[] { "BA-ENG" }),
            new("psychological-sciences-education", "SPSES", "School of Psychological Sciences, Education and Social Work", "Block C",
                "Focuses on human behaviour, clinical and counselling foundations, and community well-being.",
                new[] { "BSC-PSY" })
        };

        public static readonly Dictionary<string, ProgrammeInfo> Programmes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["BCA"] = new("BCA", "Bachelor of Computer Applications (BCA Honours)", "UG", "sciences", "School of Sciences",
                "Department of Computer Science", "3 / 4 Years (Honours)",
                "Comprehensive undergraduate computing degree covering relational databases, algorithms, full-stack web engineering, and software architecture.",
                "Pass in 10+2 / PUC / equivalent from a recognized board with Mathematics / Computer Science / Statistics.",
                new[] { "Sem 1–2: C Programming, Digital Logic, Discrete Mathematics, Web Foundations", "Sem 3–4: Data Structures, Relational DBMS (BCA302), Operating Systems, Software Engineering", "Sem 5–6: Full-Stack .NET & Cloud, AI/ML Foundations, Major Capstone Project" },
                new[] { "Design normalized BCNF relational schemas and transaction-safe applications.", "Architect full-stack web platforms with secure role-based access control." },
                new[] { "Software Engineer", "Database Administrator", "Full-Stack Developer", "Systems Analyst" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BSCDS"] = new("BSCDS", "BSc Data Science & Statistics (Honours)", "UG", "sciences", "School of Sciences",
                "Department of Computer Science & Statistics", "3 / 4 Years (Honours)",
                "Interdisciplinary quantitative programme blending statistical inference, Python/R computing, and predictive modelling.",
                "Pass in 10+2 / PUC with Mathematics and Statistics / Computer Science.",
                new[] { "Sem 1–2: Probability Theory, Linear Algebra, Python Programming", "Sem 3–4: Statistical Inference, SQL & Data Warehousing, Machine Learning", "Sem 5–6: Deep Learning, Big Data Analytics, Applied Research Thesis" },
                new[] { "Build reproducible statistical pipelines and validated predictive models.", "Communicate quantitative findings through clear data visualizations." },
                new[] { "Data Analyst", "Junior Data Scientist", "Quantitative Researcher", "BI Engineer" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BBA"] = new("BBA", "Bachelor of Business Administration (BBA Honours)", "UG", "business-management", "School of Business and Management",
                "Department of Management Studies", "3 / 4 Years (Honours)",
                "Structured management degree building analytical capability in corporate finance, marketing strategy, operations, and business analytics.",
                "Pass in 10+2 / PUC in any stream from a recognized board.",
                new[] { "Sem 1–2: Principles of Management, Financial Accounting, Microeconomics", "Sem 3–4: Corporate Finance, Marketing Analytics, Organizational Behaviour", "Sem 5–6: Strategic Management, Entrepreneurship, Industry Internship" },
                new[] { "Evaluate corporate financial statements and capital allocation decisions.", "Formulate data-informed marketing and operational strategies." },
                new[] { "Business Analyst", "Management Trainee", "Marketing Strategist", "Financial Associate" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BCOM"] = new("BCOM", "Bachelor of Commerce (BCom Finance & Accountancy)", "UG", "commerce-finance", "School of Commerce, Finance and Accountancy",
                "Department of Commerce", "3 / 4 Years (Honours)",
                "Rigorous commerce programme aligned with international accounting standards, corporate taxation, and financial modelling.",
                "Pass in 10+2 / PUC with Commerce / Accountancy / Mathematics.",
                new[] { "Sem 1–2: Financial Accounting, Business Law, Cost Accounting", "Sem 3–4: Corporate Accounting, Direct & Indirect Taxation, Auditing", "Sem 5–6: International Financial Reporting, Investment Management" },
                new[] { "Prepare audited corporate financial statements and tax compliance filings.", "Analyze portfolio risk and capital market instruments." },
                new[] { "Financial Analyst", "Audit Associate", "Tax Consultant", "Corporate Accountant" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BA-ECON"] = new("BA-ECON", "BA Economics (Honours)", "UG", "social-sciences", "School of Social Sciences",
                "Department of Economics", "3 / 4 Years (Honours)",
                "Combines macroeconomic theory, econometrics, and public policy analysis for economic research and consulting careers.",
                "Pass in 10+2 / PUC from a recognized board; Mathematics recommended.",
                new[] { "Sem 1–2: Microeconomics, Macroeconomics, Mathematical Economics", "Sem 3–4: Econometrics, Public Finance, Development Economics", "Sem 5–6: International Trade, Policy Evaluation Dissertation" },
                new[] { "Apply econometric models to empirical policy and market datasets.", "Evaluate fiscal and monetary policy impacts." },
                new[] { "Economic Analyst", "Policy Researcher", "Financial Consultant" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BA-ENG"] = new("BA-ENG", "BA English & Communication Studies", "UG", "humanities-performing-arts", "School of Humanities and Performing Arts",
                "Department of English and Cultural Studies", "3 / 4 Years (Honours)",
                "Explores literary criticism, cultural studies, media writing, and professional communication.",
                "Pass in 10+2 / PUC from a recognized board.",
                new[] { "Sem 1–2: Literary Foundations, Academic Writing, Cultural History", "Sem 3–4: Media & Communication Theory, Postcolonial Literature", "Sem 5–6: Editorial Publishing, Research Dissertation" },
                new[] { "Produce publication-grade critical essays and editorial communications.", "Analyze media narratives across cultural contexts." },
                new[] { "Editorial Specialist", "Corporate Communications", "Media Researcher" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["BSC-PSY"] = new("BSC-PSY", "BSc Psychology (Honours)", "UG", "psychological-sciences-education", "School of Psychological Sciences, Education and Social Work",
                "Department of Psychology", "3 / 4 Years (Honours)",
                "Grounded in cognitive, developmental, and experimental psychology with supervised laboratory practicals.",
                "Pass in 10+2 / PUC from a recognized board.",
                new[] { "Sem 1–2: Foundations of Psychology, Biological Bases of Behaviour", "Sem 3–4: Cognitive Psychology, Psychometrics, Research Methodology", "Sem 5–6: Clinical Foundations, Counselling Practicum" },
                new[] { "Design ethical behavioural experiments and interpret psychometric assessments.", "Apply evidence-based counselling frameworks." },
                new[] { "Counselling Assistant", "HR Specialist", "Behavioural Researcher" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["MCA"] = new("MCA", "Master of Computer Applications (MCA)", "PG", "sciences", "School of Sciences",
                "Department of Computer Science", "2 Years (4 Semesters)",
                "Postgraduate computing degree focused on enterprise software engineering, distributed databases, cloud infrastructure, and cybersecurity.",
                "Bachelor's degree with 50%+ aggregate and Mathematics at 10+2 or graduation level.",
                new[] { "Sem 1–2: Advanced DBMS, Algorithms, Cloud Architecture, Enterprise .NET", "Sem 3–4: Distributed Systems, AI Engineering, Industry Internship & Thesis" },
                new[] { "Architect scalable enterprise systems and database-backed microservices.", "Lead technical teams through full SDLC verification." },
                new[] { "Senior Software Engineer", "Solutions Architect", "Cloud Engineer" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["MSC-DS"] = new("MSC-DS", "MSc Data Science", "PG", "sciences", "School of Sciences",
                "Department of Computer Science & Statistics", "2 Years (4 Semesters)",
                "Advanced postgraduate training in statistical learning, NLP, distributed data pipelines, and applied AI.",
                "Bachelor's degree in CS, Mathematics, Statistics, or Engineering with 50%+ aggregate.",
                new[] { "Sem 1–2: Statistical Learning, Big Data Engineering, Optimization", "Sem 3–4: Deep Learning, MLOps, Industry Capstone" },
                new[] { "Deploy production machine learning systems with rigorous evaluation.", "Design scalable ETL and analytical data warehouses." },
                new[] { "Data Scientist", "ML Engineer", "Analytics Lead" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["MBA"] = new("MBA", "Master of Business Administration (MBA)", "PG", "business-management", "School of Business and Management",
                "Department of Management Studies", "2 Years (Trimester / Semester)",
                "Postgraduate management programme cultivating strategic decision-making, financial leadership, and global business acumen.",
                "Bachelor's degree with 50%+ aggregate plus valid MAT / CAT / XAT / CMAT / ATMA score.",
                new[] { "Year 1: Managerial Economics, Corporate Finance, Marketing, Operations", "Year 2: Functional Electives, Summer Internship, Strategy Capstone" },
                new[] { "Lead cross-functional business units with financial and ethical rigour.", "Execute market-entry and operational transformation plans." },
                new[] { "Management Consultant", "Product Manager", "Investment Analyst" },
                "Refer to official christuniversity.in fee schedule for 2026–27"),

            ["MCOM"] = new("MCOM", "Master of Commerce (MCom)", "PG", "commerce-finance", "School of Commerce, Finance and Accountancy",
                "Department of Commerce", "2 Years (4 Semesters)",
                "Advanced study in corporate finance, IFRS reporting, econometric research, and taxation.",
                "BCom / BBM / BBA degree with 50%+ aggregate.",
                new[] { "Year 1: Advanced Financial Management, Corporate Governance, Research Methods", "Year 2: Derivatives, International Finance, Thesis" },
                new[] { "Conduct empirical financial research and corporate valuation.", "Advise organizations on regulatory and tax compliance." },
                new[] { "Corporate Controller", "Financial Researcher", "Lecturer" },
                "Refer to official christuniversity.in fee schedule for 2026–27")
        };

        public static readonly List<NewsArticleInfo> NewsArticles = new()
        {
            new("dbms-bca381-evaluation", "Academic Notice", "December 2026",
                "BCA381-4 DBMS Project Architecture & Demonstration Schedule",
                "Department of Computer Science publishes evaluation guidelines for Semester IV relational database and ASP.NET Core MVC projects.",
                "The Department of Computer Science at Bangalore Yeshwanthpur Campus has issued the Semester IV evaluation schedule for BCA381-4. Teams must demonstrate normalized BCNF schemas, stored procedures, triggers, views, and end-to-end MVC integration in Block B Lab 201.",
                "/images/prompt_academic_excellence.jpg"),
            new("smart-campus-services-launch", "Campus Services", "December 2026",
                "Unified Smart Cafeteria Token Queue & Block A/B Parking Directory",
                "Enrolled students and faculty can pre-order cafeteria meals and view Block A/B parking availability via UniChrist ERP.",
                "To reduce morning and lunch break queues, the UniChrist Smart Cafeteria module generates digital pickup tokens while decrementing kitchen inventory atomically. Smart Parking tracks two-wheeler, four-wheeler, and EV charging slots across Blocks A and B.",
                "/images/prompt_life_at_christ.jpg"),
            new("admissions-2026-cycle", "Admissions", "November 2026",
                "Admissions Cycle 2026–2027 Guidelines Published for BYC Programmes",
                "Prospective applicants can review UG and PG eligibility criteria, selection rounds, and official application pathways.",
                "CHRIST (Deemed to be University) invites applications for Undergraduate and Postgraduate programmes across all six schools at the Bangalore Yeshwanthpur Campus. Selection includes Entrance Assessment, Skill Assessment, Micro-Presentation, and Personal Interview.",
                "/images/prompt_campus_aerial.jpg")
        };

        public static readonly List<DepartmentInfo> Departments = new()
        {
            new("computer-science", "Department of Computer Science", "sciences", "School of Sciences", "Block B, Floors 2–3", "cs.byc@christuniversity.in",
                "Delivers undergraduate and postgraduate computing education in algorithms, relational database engineering, cloud systems, and full-stack software architecture.",
                new[] { "DBMS & Software Engineering Lab (Lab 201)", "Cloud & Systems Studio", "Student Project & Research Commons" },
                new[] { "BCA", "MCA" }),
            new("data-science", "Department of Data Science & Statistics", "sciences", "School of Sciences", "Block B, Floor 4", "datascience.byc@christuniversity.in",
                "Combines statistical inference, machine learning, and scalable data engineering for empirical research and industry analytics.",
                new[] { "Statistical Computing Lab", "Applied AI & Analytics Lab" },
                new[] { "BSCDS", "MSC-DS" }),
            new("management-studies", "Department of Management Studies", "business-management", "School of Business and Management", "Block A, Floors 3–4", "sbm.byc@christuniversity.in",
                "Develops ethical business leadership through case-based pedagogy, corporate strategy, marketing analytics, and finance.",
                new[] { "Case Study Seminar Theatre", "Business Analytics Simulation Lab" },
                new[] { "BBA", "MBA" }),
            new("commerce-finance", "Department of Commerce & Finance", "commerce-finance", "School of Commerce, Finance and Accountancy", "Block A, Floor 2", "commerce.byc@christuniversity.in",
                "Focuses on corporate accounting, financial markets, taxation, and international auditing standards.",
                new[] { "Financial Markets & Accounting Lab", "Commerce Seminar Hall" },
                new[] { "BCOM", "MCOM" }),
            new("economics-humanities", "Department of Economics & Humanities", "social-sciences", "School of Social Sciences", "Block C, Floors 1–2", "humanities.byc@christuniversity.in",
                "Integrates quantitative econometrics, public policy analysis, English literature, and media communication.",
                new[] { "Econometrics & Policy Studio", "Media & Communication Workshop" },
                new[] { "BA-ECON", "BA-ENG" }),
            new("psychology-education", "Department of Psychological Sciences", "psychological-sciences-education", "School of Psychological Sciences, Education and Social Work", "Block C, Floor 3", "psychology.byc@christuniversity.in",
                "Advances behavioural science, psychometric assessment, and community counselling through supervised laboratory practice.",
                new[] { "Experimental Psychology Lab", "Counselling & Observation Suite" },
                new[] { "BSC-PSY" })
        };

        public static readonly List<CampusEventInfo> Events = new()
        {
            new("finovate-capital-markets-2026", "Business", "6 November 2026", "", "BYC", "Finovate · School of Business and Management", "Capital Markets for Everyone", "The finance and economics club hosted a seminar on retail investing and capital markets.", "https://campusnewsbyc.wordpress.com/2026/11/", "Campus news", ""),
            new("elevare-fireside-2026", "Business", "29 October 2026", "", "Seminar Hall 1", "Elevare · School of Business and Management", "Fireside Chat on Student Engagement", "The BBA club organised a discussion on student engagement.", "https://campusnewsbyc.wordpress.com/page/3/", "Campus news", ""),
            new("stratix-leadership-2026", "Business", "9 September 2026", "", "BYC", "STRATIX · School of Business and Management", "Team Building & Cross-Functional Leadership for Data Analysts", "A guest session on collaboration and leadership for analytics students.", "https://campusnewsbyc.wordpress.com/2026/09/", "Campus news", ""),
            new("people-orientation-2026", "Business", "7 July 2026", "", "BYC", "PEOPLE · Department of Commerce", "PEOPLE Club Orientation", "An introduction to the human resources club and its professional learning opportunities.", "https://campusnewsbyc.wordpress.com/2026/07/07/orientation-on-people-department-of-commerce/", "Campus news", ""),
            new("cubyc-fest-2027", "Culture", "January 2027 · exact dates unconfirmed", "", "BYC", "CHRIST Yeshwanthpur", "CUBYC FEST 2027", "A third-party calendar lists a January cultural fest. The linked university fest site exists, but its schedule could not be independently read. Confirm dates and registration before making plans.", "https://campass.in/events/cubyc-fest-2027", "Unconfirmed upcoming", "https://cubycfest.christuniversity.in/"),
            new("lumina-2026", "Culture", "10 December 2026", "", "BYC", "Campus programme", "LUMINA — Illuminating Life with Joy", "The university gallery documents this December campus activity.", "https://byc.christuniversity.in/student-life/yeshwanthpur-campus/", "Gallery record", ""),
            new("rotaract-installation-2026", "Service", "4 November 2026", "", "BYC", "Rotaract Club", "Rotaract Club Installation", "The campus gallery lists the installation of the Rotaract Club.", "https://byc.christuniversity.in/department-activities/statistics_and-_data_science/support-and-assistance/main-campus/blog/our-programmes/DP%28PHD%29/blog/our-programmes/DP%28PHD%29/blog/our-programmes/DP%28PHD%29/our-programmes/DP%28PHD%29/27", "Gallery record", ""),
            new("aarambh-2026", "Culture", "18 September 2026", "", "Activity Hub, Central Block", "School of Sciences Student’s Association", "AARAMBH 2026 (SRISHTI)", "The sciences association announced a cultural contest spanning dance, theatre, music and fashion, with the Computer Science and Statistics & Data Science departments.", "https://byc.christuniversity.in/events/34527", "Past announcement", ""),
            new("cubyc-spo-2026", "Sports", "15 September 2026 · inauguration", "", "BYC", "Department of Physical Education", "CUBYC-SPO 2026–27", "The national-level intercollegiate tournament includes football, basketball, beach volleyball, table tennis, yoga and chess.", "https://byc.christuniversity.in/events/34464", "Past announcement", "https://sites.google.com/christuniversity.in/cubycspo/home"),
            new("samagra-valedictory-2026", "Technology", "25 February 2026", "", "BYC", "SAMAGRA", "SAMAGRA Association Valedictory", "The university event archive records the association valedictory.", "https://byc.christuniversity.in/events/31680", "Past announcement", ""),
            new("fractal-2026", "Academic", "19 February 2026", "", "BYC", "Abhisaran / Mathematics", "FRACTAL 2026", "An intercollegiate mathematics festival focused on reasoning, problem solving and collaborative competitions.", "https://byc.christuniversity.in/uploads/festivals/Intercollegiate%20Fest%20-%20Fractal%202026_20260401114015.pdf", "Activity report", ""),
            new("vizerion-drive-2025", "Technology", "22 August 2025", "", "A Block T-Junction", "Vizerion / SAMAGRA", "Vizerion Gaming Club Promotion Drive", "The Computer Science department documented a gaming club recruitment and promotion activity.", "https://byc.christuniversity.in/uploads/activities/22_20251120043852.pdf", "Activity report", ""),
            new("swo-orientation-2024", "Culture", "6 July 2024", "", "C511", "Student Welfare Office", "SWO Orientation", "An orientation introduced welfare activities, cultural festivals and choir auditions.", "https://byc.christuniversity.in/uploads/activities/SWO_Report_20250915035830.pdf", "Activity report", ""),
            new("byc-tech-symposium-2026", "Archive", "No confirmed date", "", "Not applicable", "UniChrist academic prototype", "Retired sample: Technology symposium", "This earlier example was not an official university announcement. Explore the source-linked campus event catalogue instead.", "https://byc.christuniversity.in/events", "Retired prototype", ""),
            new("dbms-hackathon-2026", "Archive", "No confirmed date", "", "Not applicable", "UniChrist academic prototype", "Retired sample: Coding and database challenge", "This earlier example was not an official university announcement. Explore the source-linked campus event catalogue instead.", "https://byc.christuniversity.in/events", "Retired prototype", ""),
            new("darpan-cultural-evening", "Archive", "No confirmed date", "", "Not applicable", "UniChrist academic prototype", "Retired sample: Cultural evening", "This earlier example was not an official university announcement. Explore the source-linked campus event catalogue instead.", "https://byc.christuniversity.in/events", "Retired prototype", "")
        };

        public static readonly List<ResearchCentreInfo> ResearchCentres = new()
        {
            new("computing-data-systems", "Computing & Data Systems Laboratory", "Block B, Floor 2 (Lab 201)", "Relational Databases, Distributed Systems & Applied ML",
                "Supports faculty-guided undergraduate and postgraduate research in BCNF relational architectures, query optimization, and applied machine learning.",
                new[] { "48-seat Dual-Boot Systems & DBMS Lab", "Local Testbed Servers for ASP.NET Core & MySQL", "Student Capstone Presentation Corner" },
                new[] { "BCA381-4 DBMS Engineering Projects", "MCA & MSc Data Science Thesis Mentorship" }),
            new("quantitative-finance-analytics", "Quantitative Finance & Business Analytics Cell", "Block A, Floor 3", "Financial Modelling, Econometrics & Market Microstructure",
                "Provides empirical datasets, spreadsheet modelling workshops, and interdisciplinary faculty supervision across Commerce, Management, and Economics.",
                new[] { "Financial Analytics Workstation Suite", "Case-Method Seminar Theatre" },
                new[] { "BBA / BCom Honours Research Dissertations", "MBA Analytics Capstone" }),
            new("behavioural-social-inquiry", "Centre for Behavioural & Social Inquiry", "Block C, Floor 3", "Psychometrics, Policy Evaluation & Community Outreach",
                "Conducts supervised psychometric practicums, qualitative field studies, and community-engaged research in partnership with CSA.",
                new[] { "Experimental Psychology Observation Suite", "Community Fieldwork Coordination Desk" },
                new[] { "BSc Psychology Honours Lab Practicums", "BA Economics Policy Briefs" })
        };

        public static readonly Dictionary<string, TopicPageInfo> ResearchTopics = new(StringComparer.OrdinalIgnoreCase)
        {
            ["areas"] = new("areas", "Research", "Interdisciplinary Research Areas", "Priority domains across BYC's six academic schools.",
                "Faculty and scholars collaborate across computing systems, statistical modelling, sustainable business, and human behaviour.",
                new[] { "Relational & Distributed Data Engineering", "Applied Artificial Intelligence & Statistical Inference", "Corporate Governance, Fintech & Sustainable Markets", "Community Psychology, Education & Public Policy" },
                "Explore Research Centres", "/research/centres"),
            ["publications"] = new("publications", "Research", "Research Publications & Repositories", "Indexed institutional scholarship and student project archives.",
                "CHRIST scholars publish in peer-reviewed journals and present at national and international symposia. Official repository records are maintained on the university research portal.",
                new[] { "Searchable Knowledge Commons Digital Journal Access", "Annual Student Research Symposium Proceedings", "Open-Access Institutional Repository (christuniversity.in)" },
                "Official Research Portal", "https://christuniversity.in/research"),
            ["innovation"] = new("innovation", "Research", "Innovation & Startup Incubation", "From classroom prototype to validated campus and civic solutions.",
                "The BYC Innovation & Incubation cell mentors student teams building software systems, social enterprises, and analytical tools.",
                new[] { "Prototype Mentorship & Technical Architecture Reviews", "Inter-School Ideathons & DBMS Hackathons", "Industry Mentor Office Hours" },
                "Student Research Opportunities", "/research/student-opportunities"),
            ["student-opportunities"] = new("student-opportunities", "Research", "Student Research Opportunities", "Undergraduate research assistantships, capstone tracks, and funded fellowships.",
                "UG and PG students can join faculty-led reading groups, present at the BYC Tech Symposium, and complete Honours dissertations in Semester VII–VIII.",
                new[] { "Honours Research Track (4th Year)", "Faculty-Mentored Summer Research Internships", "Conference Travel & Publication Support Policy" },
                "View Doctoral Pathways", "/research/doctoral"),
            ["doctoral"] = new("doctoral", "Research", "Doctoral (PhD) Research Programme", "Structured doctoral training under UGC norms.",
                "Full-time and part-time PhD scholars complete mandatory coursework in research methodology before advancing to Doctoral Committee reviews.",
                new[] { "Research Methodology & Ethics Coursework", "Access to Knowledge Commons Databases", "Regular Progress Seminars & Viva Voce" },
                "Academic Doctoral Page", "/academics/doctoral")
        };

        public static readonly Dictionary<string, TopicPageInfo> PlacementTopics = new(StringComparer.OrdinalIgnoreCase)
        {
            ["career-services"] = new("career-services", "Placements", "Career Services & Guidance", "Personalized career counselling, resume clinics, and higher-studies advising.",
                "The Centre for Placement & Career Guidance supports students from Semester III onward with career mapping across industry roles, civil services, and postgraduate fellowships.",
                new[] { "1-on-1 Resume & Portfolio Reviews", "Higher Education & International Admissions Advising", "Alumni Mentorship Roundtables" },
                "Explore Training Programmes", "/placements/training"),
            ["recruitment"] = new("recruitment", "Placements", "Campus Recruitment Process", "Transparent, structured hiring drives coordinated with visiting organizations.",
                "Organizations conduct pre-placement talks, aptitude assessments, technical rounds, and HR interviews on campus or in hybrid mode.",
                new[] { "Student Registration via Placement Cell", "Pre-Placement Talks & Role Briefings", "Structured Assessment & Interview Scheduling" },
                "Internship Pathways", "/placements/internships"),
            ["internships"] = new("internships", "Placements", "Summer & Final-Semester Internships", "Credit-bearing industry and research internships across UG and PG degrees.",
                "Mandatory and optional internships connect classroom theory in software engineering, finance, analytics, and psychology with real organizational workflows.",
                new[] { "6–8 Week Summer Internships (UG)", "Semester-Long Industry Capstone (MCA / MBA)", "Faculty Mentor & Industry Supervisor Evaluation" },
                "Student Opportunities", "/placements/student-opportunities"),
            ["training"] = new("training", "Placements", "Aptitude & Technical Readiness Training", "Curated workshops integrated into the academic calendar.",
                "Training modules cover quantitative aptitude, verbal reasoning, data structures, SQL/DBMS design, case interviews, and professional communication.",
                new[] { "Quantitative & Logical Reasoning Labs", "Mock Technical & HR Interview Panels", "Group Discussion & Micro-Presentation Clinics" },
                "View Placement Reports", "/placements/reports"),
            ["reports"] = new("reports", "Placements", "Placement Reports & Disclosures", "Verified annual institutional disclosures.",
                "To avoid fabricating unverified statistics or salary figures in this academic prototype, official placement reports and NIRF graduation outcomes are linked directly to CHRIST University's published disclosures.",
                new[] { "Official NIRF & Institutional Placement Disclosures", "School-wise Career Progression Summaries", "Higher Studies & Entrepreneurship Outcomes" },
                "Official CHRIST Placement Cell", "https://christuniversity.in/placement"),
            ["student-opportunities"] = new("student-opportunities", "Placements", "Student Career & Leadership Opportunities", "Campus ambassador roles, hackathons, and skill certifications.",
                "Students build verified portfolios through ACM Student Chapter events, case competitions, and interdisciplinary project showcases.",
                new[] { "BYC Annual Tech & Management Symposia", "Departmental Coding & Analytics Challenges", "Peer Mentorship & Placement Volunteer Corps" },
                "Back to Placements Overview", "/placements")
        };

        public static readonly Dictionary<string, TopicPageInfo> CampusLifeTopics = new(StringComparer.OrdinalIgnoreCase)
        {
            ["infrastructure"] = new("infrastructure", "Campus Life", "Campus Infrastructure & Academic Spaces", "Purpose-built academic blocks designed for collaborative learning.",
                "Blocks A, B, and C house smart classrooms, computing laboratories, seminar theatres, accessible elevators, and landscaped courtyards.",
                new[] { "Block A: Administration, Auditorium & Management", "Block B: Computing Labs (Lab 201) & Sciences", "Block C: Humanities, Psychology & Knowledge Commons" },
                "View Campus Gallery", "/campus-life/gallery"),
            ["library"] = new("library", "Campus Life", "Knowledge Commons Library", "Quiet study zones, print collections, and digital journal access.",
                "The BYC Knowledge Commons provides individual reading carrels, collaborative group tables, and OPAC catalog search.",
                new[] { "OPAC Catalogue Search & Borrowing Services", "IEEE, ACM, JSTOR & ProQuest Digital Access", "Extended Reading Hours During Examinations" },
                "Student Library OPAC (Login)", "/Account/Login"),
            ["sports"] = new("sports", "Campus Life", "Sports & Physical Recreation", "Outdoor courts, indoor games, and inter-collegiate athletics.",
                "BYC encourages balanced student wellness through basketball, volleyball, badminton, table tennis, and annual sports meets.",
                new[] { "Outdoor Multi-Sport Courts", "Indoor Recreation & Fitness Facilities", "Inter-Campus Tournaments & Coaching" },
                "Explore Student Wellness", "/campus-life/wellness"),
            ["clubs"] = new("clubs", "Campus Life", "Student Clubs & Associations", "Technical chapters, cultural wings, and social outreach.",
                "Over a dozen student-led clubs nurture leadership, stagecraft, debate, computing, and community service.",
                new[] { "ACM Student Chapter (BYC)", "Natya — Theatre & Performing Arts", "Centre for Social Action (CSA) & Eco Club" },
                "Apply in Student Portal", "/Account/Login"),
            ["cultural-activities"] = new("cultural-activities", "Campus Life", "Cultural Activities & Campus Festivals", "Celebrating diversity, arts, and student expression.",
                "Signature campus events including Bhasha Utsav, Darpan, and ethnic/literary fests bring all six schools together.",
                new[] { "Bhasha Utsav Cultural Showcase", "Darpan Annual Cultural Evening", "Literary, Music & Fine Arts Competitions" },
                "Upcoming Campus Events", "/events"),
            ["student-support"] = new("student-support", "Campus Life", "Student Support & Mentoring", "Academic mentoring, grievance redressal, and peer support.",
                "Every student is paired with a faculty mentor and has access to structured grievance redressal and disability support.",
                new[] { "Faculty Mentor-Mentee Programme", "Transparent Grievance Redressal Portal", "Scholarships & Fee Assistance Desk" },
                "Contact Student Support", "/contact"),
            ["wellness"] = new("wellness", "Campus Life", "Medical Room & Counselling (CCHS)", "On-campus healthcare and confidential student counselling.",
                "Block A houses the campus Medical Room with trained nursing staff alongside the Centre for Counselling and Health Services (CCHS).",
                new[] { "First-Aid & Outpatient Consultation (Block A)", "Confidential CCHS Psychological Counselling", "Emergency Ambulance Tie-Up on Tumkur Road" },
                "Campus Dining & Transit", "/campus-life/dining"),
            ["dining"] = new("dining", "Campus Life", "Campus Dining & Smart Cafeteria", "Hygienic multi-cuisine food courts with digital token ordering.",
                "Multiple campus kiosks serve South/North Indian meals, fresh beverages, and bakery items with UniChrist token pre-ordering.",
                new[] { "Christ Central Cafeteria & Express Kiosks", "Digital Token Queue System (Smart Cafeteria)", "Nagasandra Metro Feeder Shuttle Access" },
                "View Smart Cafeteria Demo", "/Account/Login")
        };
    }
}
