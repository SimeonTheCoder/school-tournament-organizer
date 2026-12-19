# Tournament Organizer

Used technologies:
- Backend - ASP.NET
- Frontend - Svelte with TypeScript, SASS

---

# Requirements

- .NET 10
- node.js & npm

Run the following command in `/src/TournamentOrganizer.Client` to install the frontend dependencies:

```sh
npm install
```

In order for the application to run, you must create `appsettings.json` in `/src/TournamentOrganizer.API`, following the provided example in `appsettings.Example.json`.

# Running

In `/src/TournamentOrganizer.API/`:

```sh
dotnet run
```

In `/src/TournamentOrganizer.Client/`:

```sh
npm run dev -- --open
```

The backend server will start by default at `localhost:5000`.
You can find the frontend at `localhost:5173`.