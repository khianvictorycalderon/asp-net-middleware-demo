# ASP NET Middleware Demo
Practice using custom middleware with ASP.NET.

## Preview
![Apixer Preview](preview.png)

## API Endpoints
- `/api/test`         ->       GET
- `/api/response`     ->       POST   (Protected route)

## Usage
- Header must have a `{ "ApiKey": <number> }` for a simple verification method for protected routes. Number must be even number, otherwise it is an invalid API KEY.

## Setup
1. Clone this repository by running `git clone https://github.com/khianvictorycalderon/asp-net-middleware-demo.git`
2. Update the `appsettings.Development.json` depending on your frontend origin *(The `Cors` part)*.
3. Run `dotnet run` to test backend server.

---

## Prerequisites:
- DotNet