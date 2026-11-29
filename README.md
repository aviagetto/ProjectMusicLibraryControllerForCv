Project Music Library Controller
Backendowa aplikacja w C# / .NET udostępniająca REST API do zarządzania biblioteką muzyczną. Obsługuje wykonawców, albumy, gatunki i utwory, relacje między wykonawcami a gatunkami oraz uwierzytelnianie oparte na JWT z rolami.

Projekt robiony pod CV — głównie po to, żeby pokazać strukturę warstwową, wersjonowanie API i testy.

Stack
C# / .NET (wersja: uzupełnij, np. 8.0)

ASP.NET Core Web API

PostgreSQL

Docker + Docker Compose

xUnit (testy jednostkowe i integracyjne)

Asp.Versioning (wersjonowanie API, v1.0)

JWT + role (Admin, User)

Postman (kolekcje w folderach .postman i postman)

Architektura
Projekt trzyma się zasad SOLID:

Kontrolery są rozdzielone per encja (Album, Artist, Genre, Track, Auth, Relations).

Logika biznesowa siedzi za interfejsami (IAlbumService, IArtistService, ITrackService, IGenreService, IRelationsService, IAuthService), implementacje wstrzykiwane przez DI.

Wspólna klasa ApiControllerBase z metodami pomocniczymi do zwracania błędów (NotFoundProblem, BadRequestProblem, ConflictProblem, UnauthorizedProblem).

Błędy zwracane jako ProblemDetails (RFC 7807).

Kontrolery zależą od abstrakcji, nie od konkretnych klas.

Uruchomienie
Docker Compose
bash
git clone https://github.com/aviagetto/ProjectMusicLibraryControllerForCv.git
cd ProjectMusicLibraryControllerForCv
docker-compose up -d
API wystartuje pod http://localhost:5000 (albo pod portem z compose.yaml).

Lokalnie
Wymagania: .NET SDK, PostgreSQL.

Ustaw connection string w appsettings.json lub appsettings.Development.json.

Jeśli używasz EF Core, wykonaj migracje:

bash
dotnet ef database update
Uruchom:

bash
dotnet run --project ProjectMusicLibraryController
Testy
bash
dotnet test
Testy obejmują logikę biznesową oraz testy integracyjne z PostgreSQL.

Endpointy
Wszystkie endpointy mają prefiks /api/v1 (wersjonowanie przez Asp.Versioning). Kolumna „Rola" oznacza wymaganą rolę w JWT; - oznacza dostęp publiczny.

Auth
Metoda	Endpoint	Rola	Opis
POST	/api/v1/Auth/register	-	Rejestracja użytkownika
POST	/api/v1/Auth/login	-	Logowanie, zwraca token JWT
PATCH	/api/v1/Auth/users/{id}/role	Admin	Zmiana roli użytkownika
Artist
Metoda	Endpoint	Rola	Opis
GET	/api/v1/Artist	User, Admin	Lista wykonawców
GET	/api/v1/Artist/{id}	User, Admin	Wykonawca po ID
POST	/api/v1/Artist	Admin	Utworzenie wykonawcy
PATCH	/api/v1/Artist/{id}	User, Admin	Aktualizacja wykonawcy
DELETE	/api/v1/Artist/{id}	Admin	Usunięcie wykonawcy
Album
Metoda	Endpoint	Rola	Opis
GET	/api/v1/Album	User, Admin	Lista albumów
GET	/api/v1/Album/{id}	User, Admin	Album po ID
POST	/api/v1/Album	Admin	Utworzenie albumu
PATCH	/api/v1/Album/{id}	User, Admin	Aktualizacja albumu
DELETE	/api/v1/Album/{id}	Admin	Usunięcie albumu
Genre
Metoda	Endpoint	Rola	Opis
GET	/api/v1/Genre	User, Admin	Lista gatunków
GET	/api/v1/Genre/{id}	User, Admin	Gatunek po ID
POST	/api/v1/Genre	Admin	Utworzenie gatunku
PATCH	/api/v1/Genre/{id}	User, Admin	Aktualizacja gatunku
DELETE	/api/v1/Genre/{id}	Admin	Usunięcie gatunku
Track
Metoda	Endpoint	Rola	Opis
GET	/api/v1/Track	User, Admin	Lista utworów
GET	/api/v1/Track/{id}	User, Admin	Utwór po ID
POST	/api/v1/Track	Admin	Utworzenie utworu
POST	/api/v1/Track/bulk	Admin	Masowe utworzenie utworów
PATCH	/api/v1/Track/{id}	User, Admin	Aktualizacja utworu
DELETE	/api/v1/Track/{id}	Admin	Usunięcie utworu
Relations
Metoda	Endpoint	Rola	Opis
GET	/api/v1/Relations/{artistId}/genres	User, Admin	Gatunki przypisane do wykonawcy
POST	/api/v1/Relations/{artistId}/genres/{genreId}	Admin	Przypisanie gatunku do wykonawcy
DELETE	/api/v1/Relations/{artistId}/genres/{genreId}	Admin	Usunięcie przypisania
Kody odpowiedzi
200 / 201 / 204 — sukces

400 — niepoprawne dane (ProblemDetails)

401 — brak lub niepoprawny token

404 — zasób nie istnieje

409 — konflikt (zajęta nazwa użytkownika, istniejąca relacja itp.)

Przykłady
Poniżej kilka przykładowych wywołań. Pola w DTO mogą się różnić od aktualnych — traktuj to jako punkt odniesienia, nie jako pełną specyfikację.

Rejestracja
http
POST /api/v1/Auth/register
Content-Type: application/json

{
  "username": "jan",
  "password": "tajnehaslo",
  "role": "User"
}
Odpowiedź:

http
204 No Content
Konflikt (zajęta nazwa):

http
409 Conflict
Content-Type: application/problem+json

{
  "title": "Conflict Problem",
  "detail": "Username 'jan' is already taken",
  "status": 409
}
Logowanie
http
POST /api/v1/Auth/login
Content-Type: application/json

{
  "username": "jan",
  "password": "tajnehaslo"
}
Odpowiedź:

http
200 OK
Content-Type: application/json

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
Błędne dane:

http
401 Unauthorized
Content-Type: application/problem+json

{
  "title": "Unauthorized Problem",
  "detail": "Invalid credentials",
  "status": 401
}
Utworzenie wykonawcy (Admin)
http
POST /api/v1/Artist
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Nirvana",
  "country": "USA"
}
Odpowiedź:

http
201 Created
Location: /api/v1/Artist/1
Content-Type: application/json

{
  "id": 1,
  "name": "Nirvana",
  "country": "USA"
}
Pobranie albumu po ID
http
GET /api/v1/Album/1
Authorization: Bearer <token>
Odpowiedź:

http
200 OK
Content-Type: application/json

{
  "id": 1,
  "title": "Nevermind",
  "releaseDate": "1991-09-24",
  "artistId": 1
}
Brak zasobu:

http
404 Not Found
Content-Type: application/problem+json

{
  "title": "Resource Not Found",
  "detail": "Album not found",
  "status": 404
}
Masowe dodanie utworów (Admin)
http
POST /api/v1/Track/bulk
Authorization: Bearer <token>
Content-Type: application/json

[
  { "title": "Smells Like Teen Spirit", "duration": 301, "trackNumber": 1, "albumId": 1 },
  { "title": "In Bloom", "duration": 254, "trackNumber": 2, "albumId": 1 }
]
Odpowiedź:

http
201 Created
Content-Type: application/json

[
  { "id": 1, "title": "Smells Like Teen Spirit", "duration": 301, "trackNumber": 1, "albumId": 1 },
  { "id": 2, "title": "In Bloom", "duration": 254, "trackNumber": 2, "albumId": 1 }
]
Przypisanie gatunku do wykonawcy (Admin)
http
POST /api/v1/Relations/1/genres/2
Authorization: Bearer <token>
Odpowiedź przy sukcesie:

http
200 OK
Konflikt, jeśli relacja już istnieje:

http
409 Conflict
Content-Type: application/problem+json

{
  "title": "Conflict Problem",
  "detail": "Already linked",
  "status": 409
}
Struktura projektu
text
ProjectMusicLibraryController/
  Controllers/           Album, Artist, Genre, Track, Auth, Relations
  Controllers/Base/      ApiControllerBase
  Interfaces/            I*Service
  DTOs/                  modele żądań i odpowiedzi
ProjectMusicLibraryController.Tests/   testy jednostkowe i integracyjne
.postman/                kolekcje Postman
postman/                 dodatkowe kolekcje i środowiska
compose.yaml             konfiguracja Docker Compose
ProjectMusicLibraryController.sln
Dokumentacja API
Do ręcznego testowania najwygodniej użyć kolekcji Postman z folderów .postman i postman. Po imporcie masz gotowe zapytania do wszystkich metod.

Licencja
Projekt robiony pod portfolio. Jeśli chcesz wykorzystać kod — napisz do autora.

Autor
aviagetto
https://github.com/aviagetto

Если хочешь, могу ещё:

подставить реальные DTO из твоих DTOs/*.cs, чтобы примеры были 1:1 с кодом (сейчас поля в примерах — мои предположения по названиям: name, country, title, duration, trackNumber, albumId);

убрать раздел «Architecture», если он кажется лишним;

сделать англоязычную версию или двуязычную.

давай еще дто
Хорошо, но чтобы примеры были точные, а не «примерно похожие», скинь содержимое файлов из папки DTOs — хотя бы AlbumDto.cs, ArtistDto.cs, GenreDto.cs, TrackDto.cs, AuthDto.cs. Я по ним подгоню примеры запросов/ответов под реальные поля.

Пока могу дать шаблон раздела с DTO — вставишь его в README после раздела «Przykłady» и заполнишь поля, когда пришлёшь файлы. Или, если хочешь, я могу прямо сейчас расписать DTO по тем названиям полей, которые уже видны в контроллерах (Id, Title, ReleaseDate, ArtistId, Name, Country, Duration, TrackNumber, AlbumId, Username, Password, Role, Token), и ты потом просто поправишь, если что-то не совпадёт.

Вот такой раздел можно добавить:

DTO
Poniżej modele żądań i odpowiedzi używane przez API. Nazwy pól odpowiadają temu, co widać w kontrolerach — jeśli w kodzie są inne, popraw.

Auth
RegisterRequestDTO (żądanie)

Pole	Typ	Opis
username	string	Nazwa użytkownika
password	string	Hasło
role	string	Rola: User lub Admin
LoginRequestDTO (żądanie)

Pole	Typ	Opis
username	string	Nazwa użytkownika
password	string	Hasło
LoginResponse (odpowiedź)

Pole	Typ	Opis
token	string	Token JWT
UpdateRoleRequestDTO (żądanie)

Pole	Typ	Opis
role	string	Nowa rola: User lub Admin
Artist
CreateArtistRequestDto (żądanie)

Pole	Typ	Opis
name	string	Nazwa wykonawcy
country	string	Kraj pochodzenia
UpdateArtistRequestDto (żądanie)

Pole	Typ	Opis
name	string	Nazwa wykonawcy
country	string	Kraj pochodzenia
ArtistResponseDto (odpowiedź)

Pole	Typ	Opis
id	int	ID wykonawcy
name	string	Nazwa wykonawcy
country	string	Kraj pochodzenia
Album
CreateAlbumRequestDto (żądanie)

Pole	Typ	Opis
title	string	Tytuł albumu
releaseDate	date	Data wydania
artistId	int	ID wykonawcy
UpdateAlbumRequestDto (żądanie)

Pole	Typ	Opis
title	string	Tytuł albumu
releaseDate	date	Data wydania
artistId	int	ID wykonawcy
AlbumResponseDto (odpowiedź)

Pole	Typ	Opis
id	int	ID albumu
title	string	Tytuł albumu
releaseDate	date	Data wydania
artistId	int	ID wykonawcy
Genre
GenreCreateRequestDTO (żądanie)

Pole	Typ	Opis
name	string	Nazwa gatunku
GenreUpdateRequestDto (żądanie)

Pole	Typ	Opis
name	string	Nazwa gatunku
GenreResponseDTO (odpowiedź)

Pole	Typ	Opis
id	int	ID gatunku
name	string	Nazwa gatunku
Track
TrackCreateRequestDTO (żądanie)

Pole	Typ	Opis
title	string	Tytuł utworu
duration	int	Czas trwania w sekundach
trackNumber	int	Numer utworu na albumie
albumId	int	ID albumu
UpdateTrackRequestDto (żądanie)

Pole	Typ	Opis
title	string	Tytuł utworu
duration	int	Czas trwania w sekundach
trackNumber	int	Numer utworu na albumie
albumId	int	ID albumu
TrackResponseDTO (odpowiedź)

Pole	Typ	Opis
id	int	ID utworu
title	string	Tytuł utworu
duration	int	Czas trwania w sekundach
trackNumber	int	Numer utworu na albumie
albumId	int	ID albumu
