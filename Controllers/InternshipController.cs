using CareerLens.Models;
using Microsoft.AspNetCore.Mvc;

namespace CareerLens.Controllers;

public class InternshipController : Controller
{
    private static readonly object _sync = new();
    private static readonly List<Internship> _internships = new()
    {
        new Internship
        {
            Id = 1,
            Title = "Frontend Engineering Intern",
            Company = "BluePeak",
            Location = "Remote",
            Description = "Build responsive UI components, write accessible code, and collaborate with product designers.",
            WorkMode = "Remote",
            Duration = "12 weeks",
            FocusArea = "Engineering"
        },
        new Internship
        {
            Id = 2,
            Title = "Software Engineering Intern",
            Company = "Harbor Labs",
            Location = "New York, NY",
            Description = "Assist in shipping features, improve performance, and learn best practices for maintainable backend services.",
            WorkMode = "Hybrid",
            Duration = "10–12 weeks",
            FocusArea = "Engineering"
        },
        new Internship
        {
            Id = 3,
            Title = "Data Analytics Intern",
            Company = "Northstar Insights",
            Location = "San Francisco, CA",
            Description = "Turn raw data into clear insights using dashboards, experimentation, and stakeholder-friendly reporting.",
            WorkMode = "Hybrid",
            Duration = "11 weeks",
            FocusArea = "Data & analytics"
        },
        new Internship
        {
            Id = 4,
            Title = "Backend Engineering Intern",
            Company = "CloudForge Systems",
            Location = "Austin, TX",
            Description = "Design APIs, improve reliability, and pair with senior engineers on distributed services at scale.",
            WorkMode = "Hybrid",
            Duration = "12 weeks",
            FocusArea = "Engineering"
        },
        new Internship
        {
            Id = 5,
            Title = "Machine Learning Research Intern",
            Company = "Cortex AI",
            Location = "Cambridge, MA",
            Description = "Prototype models, evaluate datasets, and document experiments alongside the research team.",
            WorkMode = "On-site",
            Duration = "14 weeks",
            FocusArea = "Research"
        },
        new Internship
        {
            Id = 6,
            Title = "Product Design Intern",
            Company = "Meridian Studio",
            Location = "Los Angeles, CA",
            Description = "Ship flows in Figma, run usability sessions, and refine design systems with the product org.",
            WorkMode = "Hybrid",
            Duration = "10 weeks",
            FocusArea = "Design"
        },
        new Internship
        {
            Id = 7,
            Title = "Cybersecurity Intern",
            Company = "ShieldOne",
            Location = "Washington, DC",
            Description = "Support threat assessments, automate security checks, and learn incident response playbooks.",
            WorkMode = "Hybrid",
            Duration = "12 weeks",
            FocusArea = "Security"
        },
        new Internship
        {
            Id = 8,
            Title = "DevOps & Platform Intern",
            Company = "PipelineWorks",
            Location = "Seattle, WA",
            Description = "Harden CI/CD pipelines, improve observability, and contribute to infrastructure-as-code templates.",
            WorkMode = "Remote",
            Duration = "11 weeks",
            FocusArea = "Infrastructure"
        },
        new Internship
        {
            Id = 9,
            Title = "iOS Engineering Intern",
            Company = "PocketApps",
            Location = "Cupertino, CA",
            Description = "Build SwiftUI features, fix bugs, and collaborate on App Store releases with mobile leads.",
            WorkMode = "Hybrid",
            Duration = "12 weeks",
            FocusArea = "Engineering"
        },
        new Internship
        {
            Id = 10,
            Title = "Quantitative Research Intern",
            Company = "Apex Capital",
            Location = "Chicago, IL",
            Description = "Analyze market data, backtest strategies, and present findings to portfolio managers.",
            WorkMode = "On-site",
            Duration = "10 weeks",
            FocusArea = "Finance"
        },
        new Internship
        {
            Id = 11,
            Title = "Marketing Analytics Intern",
            Company = "Bloom Media",
            Location = "Denver, CO",
            Description = "Measure campaign performance, build attribution views, and partner with growth on experiments.",
            WorkMode = "Remote",
            Duration = "10–12 weeks",
            FocusArea = "Marketing"
        },
        new Internship
        {
            Id = 12,
            Title = "UX Research Intern",
            Company = "HumanFrame",
            Location = "Boston, MA",
            Description = "Plan studies, synthesize interviews, and deliver actionable insights to design and PM partners.",
            WorkMode = "Hybrid",
            Duration = "11 weeks",
            FocusArea = "Design"
        },
        new Internship
        {
            Id = 13,
            Title = "Cloud Infrastructure Intern",
            Company = "Stratus Cloud",
            Location = "Atlanta, GA",
            Description = "Optimize cost and performance across multi-region deployments with guidance from the SRE team.",
            WorkMode = "Hybrid",
            Duration = "12 weeks",
            FocusArea = "Infrastructure"
        },
        new Internship
        {
            Id = 14,
            Title = "Product Management Intern",
            Company = "Launchpad Co.",
            Location = "Remote",
            Description = "Own small roadmap slices, write crisp specs, and align engineering and stakeholders on outcomes.",
            WorkMode = "Remote",
            Duration = "10 weeks",
            FocusArea = "Product"
        },
        new Internship
        {
            Id = 15,
            Title = "Bioinformatics Intern",
            Company = "Helix Genomics",
            Location = "San Diego, CA",
            Description = "Process sequencing pipelines, validate tooling, and support computational biology projects.",
            WorkMode = "On-site",
            Duration = "14 weeks",
            FocusArea = "Research"
        }
    };

    private static int _nextId = 16;

    public IActionResult Index()
    {
        List<Internship> snapshot;
        lock (_sync)
        {
            snapshot = _internships
                .OrderBy(i => i.Id)
                .Select(i => i)
                .ToList();
        }

        ViewData["Title"] = "Internships";
        return View(snapshot);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Add Internship";
        return View(new Internship());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Internship internship)
    {
        ViewData["Title"] = "Add Internship";

        if (!ModelState.IsValid)
            return View(internship);

        lock (_sync)
        {
            internship.Id = _nextId++;
            _internships.Add(internship);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        Internship? internship;
        lock (_sync)
        {
            internship = _internships.FirstOrDefault(i => i.Id == id);
        }

        if (internship is null)
            return NotFound();

        ViewData["Title"] = "Edit Internship";
        return View(internship);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Internship internship)
    {
        ViewData["Title"] = "Edit Internship";

        if (id != internship.Id)
            internship.Id = id;

        if (!ModelState.IsValid)
            return View(internship);

        lock (_sync)
        {
            var existing = _internships.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return NotFound();

            existing.Title = internship.Title;
            existing.Company = internship.Company;
            existing.Location = internship.Location;
            existing.Description = internship.Description;
            existing.WorkMode = internship.WorkMode;
            existing.Duration = internship.Duration;
            existing.FocusArea = internship.FocusArea;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        lock (_sync)
        {
            var existing = _internships.FirstOrDefault(i => i.Id == id);
            if (existing is not null)
                _internships.Remove(existing);
        }

        return RedirectToAction(nameof(Index));
    }
}

