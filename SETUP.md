# Pushing this to GitHub

1. Create the account at github.com, then a new **public**, empty repository named
   `playwright-csharp-reference-framework` (no README, no .gitignore — this repo has both).

2. From the unzipped folder:

```bash
git init
git add .
git commit -m "Playwright + C# UI automation reference framework"
git branch -M main
git remote add origin https://github.com/USERNAME/playwright-csharp-reference-framework.git
git push -u origin main
```

3. Replace `USERNAME` in README.md (two places: the CI badge and the clone URL) with your
   GitHub handle, then commit again.

4. Verify it builds before anyone else sees it:

```bash
dotnet build
pwsh tests/UiTests/bin/Debug/net8.0/playwright.ps1 install --with-deps chromium
dotnet test
```

   The C# was syntax-checked but NuGet was unreachable in the environment it was written in,
   so this first local build is a real verification step, not a formality.

5. Pin the repo on your GitHub profile, and add a profile README.

6. Then add the link in three places on LinkedIn: Contact info → Websites (label: Portfolio),
   your resume header, and the two NiCE Projects entries, which each have a link field.
