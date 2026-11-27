# Deploying BookReviewApp (Render, free tier)

The app ships with a `Dockerfile` at the repo root, built and smoke-tested locally with
`docker build` / `docker run`. Render builds straight from that Dockerfile, so no extra
build configuration is needed.

## Database note

By default the app uses a local **SQLite** file (`BookReviewApp.db`) created on startup,
and seeds sample books/authors/reviews automatically if the database is empty
(see `InitializeDatabaseAsync` in `Program.cs`). On Render's free tier the container's
disk is **ephemeral** — the database resets on every deploy or restart, and the seed data
comes back automatically. This is fine for a portfolio/demo app. If you later need data to
persist (e.g. real user signups), point `ConnectionStrings__DefaultConnection` at a managed
Postgres/SQL database instead (requires adding the matching EF Core provider package).

## Steps

1. Push this repo to GitHub (already done: `NickiMash17/BookReviewApp`).
2. Go to https://dashboard.render.com → **New** → **Web Service**.
3. Connect your GitHub account and select the `BookReviewApp` repo.
4. Render will detect the `Dockerfile` automatically. Settings:
   - **Environment**: Docker
   - **Instance type**: Free
   - Leave build/start commands blank (the Dockerfile handles it).
5. Click **Create Web Service**. First build takes a few minutes.
6. Once live, Render gives you a URL like `https://bookreviewapp-xxxx.onrender.com`.

No extra environment variables are required for the default SQLite setup. Render's free
web services spin down after ~15 minutes of inactivity and take ~30-60s to wake back up
on the next request — normal for the free tier.
