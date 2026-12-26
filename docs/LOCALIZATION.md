# Localization

Supported interface languages for the first release:

| Locale | Display name | Default |
|---|---|---|
| `en-US` | English | Yes |
| `ru-RU` | Русский | No |

## Behavior

- First launch defaults to English unless Windows preferred language is Russian.
- The user can explicitly choose English or Russian in Settings.
- An explicit user selection takes precedence over OS language on later launches.
- Language changes apply without reinstalling; restart only when a specific Chromium-owned surface cannot be updated live.
- Do not mix languages within one screen.

## Implementation requirements

- Store user-facing strings in locale resource files, not inline in UI code.
- Use stable string keys and provide an English fallback for missing translations.
- Format dates, numbers, and messages with locale-aware APIs.
- Avoid concatenating translated fragments; use complete sentences and named placeholders.
- Test text expansion, long Russian labels, dialogs, installer pages, errors, and accessibility names.

## Initial string resources

The application resource files should use these keys as the minimum baseline:

| Key | English | Russian |
|---|---|---|
| `app.name` | ADB Browser | ADB Browser |
| `settings.language` | Language | Язык |
| `settings.appearance` | Appearance | Оформление |
| `theme.light` | Light | Светлая |
| `theme.dark` | Dark | Тёмная |
| `profiles.title` | Profiles | Профили |
| `profiles.create` | Create profile | Создать профиль |
| `profiles.open` | Open profile | Открыть профиль |
| `profiles.delete` | Delete profile | Удалить профиль |
| `common.cancel` | Cancel | Отмена |
| `common.save` | Save | Сохранить |
| `common.close` | Close | Закрыть |
| `installer.welcome` | Welcome to ADB Browser Setup | Добро пожаловать в программу установки ADB Browser |
| `installer.installLocation` | Choose install location | Выберите папку установки |
| `installer.install` | Install | Установить |
| `installer.finish` | ADB Browser is ready | ADB Browser готов к работе |
