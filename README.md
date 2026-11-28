# Student MVC App

A small ASP.NET Core MVC web app with a landing page and two student pages:

- `/` — landing page
- `/Home/Stud1` — Stud1 page
- `/Home/Stud2` — Stud2 page

The project is intentionally simple: no database, authentication, or third-party packages.

## Requirements

- .NET 11 SDK
- Visual Studio with the ASP.NET and web development workload, or Visual Studio Code with the C# Dev Kit

## Run locally

Open a terminal in the `StudentMvcApp` folder and run:

```bash
dotnet restore
dotnet run
```

Then open the local URL printed in the terminal. The included launch profile uses `http://localhost:5200`.

## Project structure

```text
StudentMvcApp/
├── Controllers/
│   └── HomeController.cs
├── Views/
│   ├── Home/
│   │   ├── Error.cshtml
│   │   ├── Index.cshtml
│   │   ├── Stud1.cshtml
│   │   └── Stud2.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   └── css/site.css
├── Program.cs
└── StudentMvcApp.csproj
```

## GitHub collaboration: Stud1 and Stud2

The intended workflow is for **Stud1 to own the original repository** and **Stud2 to contribute through a fork and pull request**.

### 1. Stud1: create and upload the repository

Create an empty GitHub repository (for example, `StudentMvcApp`). Do not initialize it with a README, since this project already includes one. In a terminal inside this project folder, run:

```bash
git init -b main
git add .
git commit -m "Initial ASP.NET Core MVC project"
git remote add origin https://github.com/<stud1-username>/StudentMvcApp.git
git push -u origin main
```

Replace `<stud1-username>` with the GitHub username that owns the original repository.

### 2. Stud2: fork and clone the repository

1. Open Stud1's repository on GitHub.
2. Click **Fork** and create the fork under Stud2's GitHub account.
3. Clone Stud2's fork and enter the project folder:

```bash
git clone https://github.com/<stud2-username>/StudentMvcApp.git
cd StudentMvcApp
```

4. Add Stud1's repository as the `upstream` remote:

```bash
git remote add upstream https://github.com/<stud1-username>/StudentMvcApp.git
git remote -v
```

### 3. Stud2: make a change on a feature branch

Create a branch before editing:

```bash
git switch -c feature/stud2-page
```

For the first contribution, edit `Views/Home/Stud2.cshtml` (and `wwwroot/css/site.css` only if needed). Then commit and push the branch to Stud2's fork:

```bash
git add .
git commit -m "Improve Stud2 page"
git push -u origin feature/stud2-page
```

### 4. Stud2: open the pull request

On GitHub, open Stud2's fork. GitHub should offer a **Compare & pull request** button for the pushed branch. Create the pull request with:

- **Base repository:** Stud1's original `StudentMvcApp` repository
- **Base branch:** `main`
- **Head repository:** Stud2's fork
- **Compare branch:** `feature/stud2-page`

Add a short description, then create the pull request.

### 5. Stud1: review and merge

Review the changed files and the conversation. Test the changes locally when appropriate. Leave comments or request changes if needed, then select **Merge pull request** when the contribution is ready.

After the merge, Stud2 can update their local `main` branch from the original repository:

```bash
git switch main
git fetch upstream
git merge upstream/main
git push origin main
```

> Keep each person's work on their own feature branch. Avoid committing directly to `main`; this keeps the pull request focused and makes review easier.
