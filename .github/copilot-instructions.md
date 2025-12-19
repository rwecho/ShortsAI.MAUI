# ShortsAI.MAUI Copilot Instructions

## Architecture & Entry Points

- **Root & Navigation:** The Root `App` spins up a single `Window` containing the shell defined in [src/ShortsAI.MAUI.App/AppShell.xaml](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/AppShell.xaml). All main tabs (Home, Tools, +, Discover, Profile) live inside this `TabBar`.
- **Routing:** All navigation must route through `Shell.Current.GoToAsync()`. The `CreationMenuPage` is a special modal entry; ensure buttons targeting it use `Shell.TabBarIsVisible="False"` and it must close via `Navigation.PopModalAsync()` in [views/CreationMenuPage.xaml.cs](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/Views/CreationMenuPage.xaml.cs).
- **Dependency Injection (DI):** In [`MauiProgram.CreateMauiApp()`](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/MauiProgram.cs):
  - Use `builder.Services.AddSingleton` for state-heavy primary views (e.g., `HomePage`, `HomeViewModel`) to preserve feed scroll position.
  - Use `builder.Services.AddTransient` for drill-down details pages to reset state on navigation.
  - Wire up Community Toolkit, MediaElement, and Fonts here.

## UI Composition & XAML Patterns

- **Feed Structure:** [HomePage.xaml](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/Views/HomePage.xaml) uses a `CarouselView` bound to `HomeViewModel.FeedItems`. It relies strictly on [FeedItemTemplateSelector](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/Selectors/FeedItemTemplateSelector.cs) to switch between `VideoFeedItem`, `TextFeedItem`, and `MusicFeedItem`.
- **Component Reusability:** Feed sub-controls (`TopNavBar`, `InteractionSidebar`, `VideoInfoOverlay`) reside in `Controls/` and rely on `MauiIcons` (native features) and `TouchBehavior`. Do not duplicate these layout logic; reuse the existing controls.
- **XAML Namespaces:** Maintain clean headers. Use `xmlns:toolkit` for CommunityToolkit and standard mappings (e.g., `xmlns:vm="clr-namespace:ShortsAI.MAUI.App.ViewModels"`, `xmlns:m="clr-namespace:ShortsAI.MAUI.App.Models"`) rather than wildcard imports.
- **Styling:** Strictly use `StaticResource` keys from [Colors.xaml](https://www.google.com/search?q=../src/ShortsAI.MAUI.App/Resources/Styles/Colors.xaml) (e.g., `AppBackground`, `Surface`, `TextPrimary`). Avoid hardcoded hex values.

## Data, ViewModel & Async Guidance

- **MVVM Pattern:** Inherit from `BaseViewModel`. Use `[ObservableProperty]` for state and `[RelayCommand]` for actions.
- **Async Safety:**
  - Always use `async/await`. **Never** use `.Result` or `.Wait()` on UI threads.
  - `[RelayCommand]` handles async void safely, but ensure `try/catch` blocks are used within service calls to prevent app crashes.
- **HomeViewModel:** Manages the feed data. Keep `LoadMoreCommand` and `RefreshCommand` naming consistent to match XAML bindings.
- **Models:** `FeedItemModel` is the driver for the Template Selector via `FeedContentType`. Ensure new feed types act as a superset of this model.

## Platform Specifics & Building

- **Platform Logic:** Target `net10.0-android`, `net10.0-ios`, and `net10.0-maccatalyst`.
- **Avoid Conditionals:** Do not use `#if ANDROID` logic inside shared XAML/View code. If platform-specific UI logic is needed, use **Partial Classes/Methods** in the `Platforms/` folder to keep the shared UI clean.
- **Validation:** Run `dotnet build ShortsAI.MAUI.sln` to compile. There are no unit tests; validation is manual via the simulator.

## Editing & Feature Expansion Rules

1.  **New Features:** When adding tabs, register the route in `AppShell` and the service in `MauiProgram`.
2.  **New Feed Types:** Update `FeedContentType` enum, add a DataTemplate in `HomePage.xaml`, and update the `FeedItemTemplateSelector`.
3.  **Custom Controls:** Follow the pattern of `ToolCard` or `TrendingListItem`: set `x:Name="this"`, bind to bindable properties, and keep logic encapsulated.
4.  **Icons (MauiIcons):** Prefer `MauiIcons` native features over manual `FontImageSource`:
    - **Markup Extension:** Use `{mi:Material Icon=Name}` for `ImageSource` (e.g., `<Image Source="{mi:Material Icon=Home}"/>`).
    - **Control:** Use `<mi:MauiIcon Icon="{mi:Material Icon=Name}"/>` for standalone icons with built-in animation support.
    - **Attached Property:** Use `mi.MauiIcon.Value="{mi:Material Icon=Name}"` on controls like `Label`, `Button`, or `Entry`.
    - **Data Binding:** Use `{mi:Material Icon={Binding IconEnum}}` directly; the library handles the conversion.
