# DiabèteCare — Frontend Angular

Espace patient du chatbot diabète, connecté à l'API ASP.NET Core.

Stack : Angular 18 (composants standalone, signals), TypeScript, RxJS, CSS.

## Lancer

```bash
npm install
npm start
```

Le site est sur `http://localhost:4200` et attend l'API sur `http://localhost:5000` (voir `src/environments`).

Avec Docker, depuis le dossier parent, pour lancer le site, l'API, PostgreSQL et Redis :

```bash
docker compose up --build
```

## Pages

- `/login`, `/register` : connexion et inscription
- `/dashboard` : tableau de bord (les glycémies affichées sont des données d'exemple)
- `/chatbot` : assistant ; si le serveur est injoignable, des réponses préparées sont utilisées
- `/history` : historique des conversations
- `/treatments` : traitements, enregistrés uniquement dans le navigateur
- `/profile` : profil médical
