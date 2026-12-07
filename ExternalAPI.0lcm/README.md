# Movie Browser
![](https://img.shields.io/badge/.NET-10.0-orange)
![](https://img.shields.io/badge/Node.js-22.22.0-blue)
### A simple full-stack project that displays movies and their respective details to the user

# Quick start
**Prerequisites:** .NET 10.0 SDK, Node.js 22.22+ 
1. Clone the repo onto your machine
2. Set your TMDB API read access token using `cd backend/MovieBrowserApi` and then `dotnet user-secrets set "TmdbApi:ApiReadAccessToken" "<TOKEN>"`
3. Set up your [seeding file](#seeding-the-database)
4. Run the backend with an `http` profile
5. Copy the `.env.example` to a `.env` file in the frontend
6. From the root folder run: `cd frontend`, `npm install`, `npm run dev`

# Overview
This project uses a backend written in C# and a frontend written in Typescript with React and TailwindCSS, using Vite. The frontend handles sending HTTP requests to, and receiving HTTP responses from the backend, displaying the data to the user, and displaying any basic error or loading messages while fetching or failing to fetch proper data from the backend.
The backend handles receiving HTTP requests, sending HTTP responses, seeding data to the database, fetching data from the database, converting internal data models to DTOs that can be safely returned to the frontend, receiving and handling pagination requests, receiving and handling specific search queries, and acting as a gateway between the frontend and an
external API. This project uses the [TMDB API](https://developer.themoviedb.org/docs/getting-started) as an external API for getting movie descriptions and ratings.
# Features
* Database seeding for easy use and easy development
* Adjustable settings via appsettings.json and command line arguments for more flexibility and an easier development process 
* DTOs for safer transfer when sending data to the frontend
* Adjustable pagination for easy sorting of records
* Search queries to allow the user to search for specific titles
* Accurate descriptions and ratings provided by [TMDB](https://www.themoviedb.org/?language=en-US)
* Tests on both the backend and frontend for reliable development
* Postman tests for simple API testing  

# Showcase
* page 1 of the home page
  <img width="1943" height="1181" alt="Image of Page 1 of the home page" src="https://github.com/user-attachments/assets/14d47712-71d7-487a-ab2e-0e8e687d0d70" />
* page 2 of the home page 
  <img width="1946" height="1186" alt="Image of Page 2 of the home page" src="https://github.com/user-attachments/assets/b3cd552f-ebb4-42a1-8a4a-246502b170b9" />
* search result
  <img width="1939" height="1188" alt="Image of a search result" src="https://github.com/user-attachments/assets/900a3116-2025-425e-8d19-32cbac860707" />
* details page for a movie
  <img width="1940" height="1183" alt="Image of a detail page for 'The Godfather' " src="https://github.com/user-attachments/assets/d1ea85fe-aa05-412f-ad6b-9e6a1540b6c7" />

# Setup
## How to set up the backend
### Seeding the database
The project includes two .xlsx files in backend/MovieBrowserApi/Seeding_Templates; one of these is a prefilled test template that you can use immediately for development purposes or just to test the project, and the other is an empty template with just the header row filled out to allow you to create your own data to seed from scratch. If you are using the blank
template, it is important that you do not edit or delete any of the header columns or the sheet name, or else the import service that reads the .xlsx file will not be able to properly extract the data and will throw a runtime exception.  
Once you have your template file, put it in your seeding folder and run the program. The default seeding folder is %LocalAppData%/Movie-Browser/Seeding and should be created automatically when you run the project for the first time. If you manually changed your seeding folder path, you'll have to place the seeding file in the specified path.  
If you do not add a seeding file to the seeding folder, the seeding service will throw a warning during runtime, but the project should still function fine, although it won't have any data to return when requested. Alternatively, if you want to skip seeding completely without receiving a warning, you can do that by using [command line args](#command-line-args)

### Command line args
There are two custom arguments that this project accepts:  
* `--skip-seeding` skips seeding; without this the project will attempt to seed data on each start up until data has been seeded into the database.
* `--skip-external-api-setup` skips verifying your TMDB API read access token. If this argument isn't present, and your read access token has not been set, the project will throw a runtime exception and will fail to start.  
You can set your arguments in backend/MovieBrowserApi/Properties/launchsettings.json by adding commandLineArgs: string under your http profile.  
<img width="714" height="529" alt="Image of launchsettings.json with a command line argument" src="https://github.com/user-attachments/assets/31739ae5-1657-4f40-a111-caba75696c49" />

### Editing appsettings.json
Your appsettings.json file can be found in backend/MovieBrowserApi  
There are several options that you'll find in your appsettings.json file; the main ones that you might want to edit are these:
* `Database:DatabaseDirectory` This defines where your Sqlite database file will be created and found. It defaults to %LocalAppData%/Movie-Browser
* `Seeding:DirectoryPath` This defines where you should place your seeding file and where it will be found by the program. It defaults to %LocalAppData%/Movie-Browser/Seeding within the default database directory.
* `FrontendDev:LocalHostPath` This is your frontend localhost port, and lets the API know to allow requests from this port. If this doesn't match your real frontend localhost port, the frontend will not be able to contact the API.
* `TmdbApi:BaseUrl` This defines the base URL to contact the TMDB API. This shouldn't be changed unless the TMDB API's public base URL has changed, or else the project won't be able to properly send requests to the TMDB API.
* `TmdbApi:ApiReadAccessToken` This is your read access token used to access the TMDB API. This should not be changed and should be left blank. This is only here for the purpose of a template. Your real read access token should be set as a [user secret.](#setting-up-user-secrets)

### Setting up user secrets
To set up your [read access token,](#how-to-get-a-read-access-token) you'll need to add it to the user secret list by running `dotnet user-secrets set TmdbApi:ApiReadAccessToken "<YOUR_TOKEN>"` in your project's terminal. Make sure that you are in backend/MovieBrowserApi or else it won't work.  
You can also check that your token has been properly added by running dotnet user-secrets list.

### How to get a read access token
To get a read access token and be able to use TMDB's public API, you'll need to create an account or sign into an existing account on the [TMDB site](https://developer.themoviedb.org/docs/getting-started); afterwards, you can go to your [API settings page](https://www.themoviedb.org/settings/api) and find it under "API Read Access Token."
<img width="1432" height="853" alt="Image showing API settings page with read access token" src="https://github.com/user-attachments/assets/f5bb66d7-3a10-41ea-ac97-d9d5e8da6adf" />

### Running the backend
You can run the backend on your machine through your IDE. The backend is meant to run on an http launch profile rather than https. Running the backend on an https launch profile may cause problems with CORS.

### Postman
A Postman.json file is found in backend/MovieBrowserApi/Postman for testing.

## How to set up the frontend
### Setting up your .env file
Copy the .env.example file to a new .env file. Set VITE_API_URL to the backend API's localhost port. The API's port defaults to http://localhost:5000, and you can find it in your launchsettings.json file at backend/MovieBrowserApi/Properties/launchSettings.json

### Picking a localhost port
The default localhost port is :5173 and should work on first run. If you change the frontend localhost port make sure it's updated properly in your backend's [appsettings.json file](#editing-appsettingsjson)

### Running the project
From the frontend, you can run `npm run dev` to start the frontend

# Technology used
A few of the notable technologies used in this project include:
* [.NET (10.0)](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/overview)
* [Entity Framework Core (10.0.15)](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/10.0.15)
* [Swagger (10.3.1)](https://www.nuget.org/packages/Swashbuckle.AspNetCore.Swagger/10.3.1)
* [ClosedXML (0.105.1)](https://www.nuget.org/packages/ClosedXML/0.105.1)
* [NUnit (4.3.2)](https://www.nuget.org/packages/NUnit/4.3.2)
* [Moq (4.21.0)](https://www.nuget.org/packages/Moq/4.21.0)
* [Vite (8.4.0)](https://www.npmjs.com/package/vite)
* [Vitest (5.1.2)](https://www.npmjs.com/package/vitest)
* [Typescript (6.0.3)](https://www.npmjs.com/package/typescript)
* [React (19.3.1)](https://www.npmjs.com/package/react)

# Attribution
This project uses TMDB and the TMDB APIs but is not endorsed, certified, or otherwise approved by TMDB.  
