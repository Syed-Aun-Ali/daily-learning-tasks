# TaskBoardMvc

ASP.NET Core MVC project featuring:
- Razor views with Tag Helpers (`asp-controller`, `asp-action`, `asp-route-id`, `asp-for`, `asp-validation-for`)
- Task creation & status toggle forms (`Create` and `ToggleComplete`)
- Bootstrap 5 `_Layout.cshtml` and partial views (`_TaskBanner.cshtml`, `_TaskCard.cshtml`)
- Custom `RequestTimingMiddleware` and routing (`/board`, `/board/item/{id}`, `/board/create`)

## Run
```bash
dotnet run
```
