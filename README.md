TP - Gran ET12 ⚽
Relevamiento 📝
En esta ocasión, nos piden realizar una librería para el backend de una aplicación de simulación de un torneo ficticio, con jugadores reales. Una modalidad parecida al Gran DT.
De los futbolistas se almacenan nombres, apellidos, apodo (opcional), fecha de nacimiento  y equipo al que pertenece. A su vez, cada jugador posee una cotización, es decir, el monto de contratarlo en las plantillas de los usuarios. El monto máximo es de $99.999.999,99 y se estima que hay un máximo de 1500 jugadores en total. Además de cada futbolista se conoce el tipo de jugador (Arquero, Defensor, Mediocampista, Delantero).
De los equipos se almacena el nombre y se sabe que no hay más de 32 equipos. Los nombres no se pueden repetir
De nuestros usuarios, es importante conocer su nombre, apellido, email (único por cada usuario), fecha de nacimiento y contraseña. El sistema deberá soportar hasta 2000 usuarios. Es importante tener en cuenta que para la persistencia del usuario, mediante un algoritmo de encriptación, todas las contraseñas tendrán una longitud fija de 64 caracteres.
Ahora bien, nuestros Usuarios son capaces de generar sus Plantillas. Se sabe que hay un monto máximo de presupuesto que es igual para todas las plantillas al igual que una cantidad máxima de jugadores a incluir (actualmente 20, pero esta cantidad puede variar). Para esta primera iteración es importante tener en cuenta que para que una plantilla sea válida, en el equipo titular tiene que haber:
1 Arquero
4 Defensores
4 Mediocampistas
2 Delanteros

Cada plantilla tiene que ser capaz de soportar una colección de jugadores titulares, otra suplente y tiene que ser capaz de saber si es válida en presupuesto, si es valida con los requerimientos de los tipos de jugador. Tiene que poder devolver el presupuesto que maneja entre las cotizaciones de los jugadores que la componen.
Para cada jugador, se va a ir cargando fecha a fecha (número entero menor a 50), una puntuación (nota decimal del 1 al 10). Es importante saber que un jugador no puede tener 2 puntuaciones para una misma fecha y que existe la posibilidad de que no tenga puntuación/registro para una determinada fecha (esto representa que no jugó esa fecha). En base a esto, una plantilla tiene que ser capaz de: Para una fecha determinada, dar el puntaje correspondiente entendiéndolo como la sumatoria de puntajes de jugadores titulares para esa fecha determinada (plantilla.PuntajeFecha(4)).
Para la carga de las puntuaciones, ciertos usuarios especiales (Administradores) pueden ingresar al sistema de igual manera que los usuarios comunes, solo que a través de un aplicativo de escritorio. La función de estos va a ser crear futbolistas y cargar sus puntuaciones.
Requisitos Funcionales 🎯
Se pide desarrollar un proyecto integro donde aplique los conocimientos adquiridos en el espacio de integración Desarrollo.
Van a tener que desarrollar un proyecto de software que cumpla con:
Tener la lógica de negocio y modelo en un proyecto de Biblioteca de clases.
Tener la GUI en otro proyecto; tiene que ser funcional con los requisitos que se planteen en cada uno de los planes de aprendizaje.
Esta lógica de negocios tiene que poder persistir y leer información en una BD Relacional (MySQL). La recomendación es implementar 
Tiene que estar documentado siguiendo las normas y técnicas vistas durante la cursada de Desarrollo.
Alcances 📏
Se va a calificar en función del avance registrado, entendiéndolo como el correcto funcionamiento de visualización, modelado y persistencia (además de su adecuada documentación) para:
Aprobación Suficiente: mapeo, visualización y funcionamiento del loguin, junto con un caso de “muchos a uno” en persistencia.
Aprobación avanzado: lo anterior, más un caso de muchos a muchos (agregar Futbolistas a las plantillas y poder visualizar por Usuario, su plantilla).
Forma de Trabajo 🛠️
Presentación 🎁
La solución de este TP tiene que estar subida en un repositorio Público de Github, donde además tiene que mantener la siguiente estructura:

|
| README.md (completo con sus datos)
|
| scripts
	|
	| 00 DDL.sql (archivo que crea su BD)
	| 01 SP.sql (archivo que contiene sus definiciones de Funcs. y Procs. Almacenados)
	| 02 Triggers.sql (archivo que contiene sus triggers)
	| 03 Inserts.sql (archivo con algunos INSERTS)
	| 04 Usuarios.sql (archivo que crea los usuarios y permisos de su proyecto)
|
| Archivo .sln
|
| Proyecto.Core (carpeta de su proyecto de biblio de clases, cambiar Proyecto por el nombre del suyo)
	| Archivos de su proyecto
|

|
| Proyecto Minimal API
	| Archivos de su proyecto
|
| doc (carpeta para guardar documentación)
	|
| DER.png (Diagrama entidad relación)
	| Diagrama de Clases.png
	| Bitacora.md/xls
|

Sobre las tecnologías 💻
Para el desarrollo de este proyecto, se tiene que usar las tecnologías vistas en clase.
C# compilado mediante el SDK .NET 10.
MySQL 8.0.X
Para poder tener una visión integrada del proyecto, les recomendamos trabajar con el editor VSCode. Si van a tener que usar el IDE Visual Studio para el diseño y programación de los formularios en WinForms.
Con respecto a la elaboración de la documentación, pueden optar por imágenes estáticas o documentación proveniente de Mermaid.js
Bitácora 📋
Es importante para la evaluación de este proyecto, llevar la bitácora al día, una tabla de doble entrada donde figuren la fecha, y las acciones que cada integrante realizó para la ejecución del mismo.
Evaluación 🧾
Para la aprobación de este trabajo, se debe cumplir con:
El mismo tiene que estar armado como se describió en su correspondiente repositorio respetando el formato mencionado.
Se tiene que cumplir con los requisitos funcionales establecidos para cada nivel de profundidad solicitado.
La documentación tiene que estar presentada en tiempo y forma.
Una vez que se verifique el cumplimiento de los puntos anteriores, se procede a la presentación y defensa oral/escrita del TP (según adecuación del plan).

## Ejecución local y evaluación

### Requisitos

- SDK .NET 10.
- MySQL 8 iniciado. XAMPP incluye MariaDB, por lo que hay que confirmar la versión usada.
- Cliente `mysql` y herramienta `mysqldump`. En XAMPP suelen estar en `C:\xampp\mysql\bin`.

### Preparar la base

Desde PowerShell, en la raíz del repositorio, ejecutar los scripts en este orden:

```powershell
$mysql = "C:\xampp\mysql\bin\mysql.exe"
$OutputEncoding = New-Object System.Text.UTF8Encoding($false)
Get-Content -Raw -Encoding UTF8 "scripts/00 DDL.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
Get-Content -Raw -Encoding UTF8 "scripts/01 SP.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
Get-Content -Raw -Encoding UTF8 "scripts/02 Triggers.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
Get-Content -Raw -Encoding UTF8 "scripts/03 Inserts.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
Copy-Item "scripts/04 Usuarios.sql" "$env:TEMP/04 Usuarios.local.sql"
# Reemplazar las claves de ejemplo del archivo temporal antes de ejecutarlo.
Get-Content -Raw -Encoding UTF8 "$env:TEMP/04 Usuarios.local.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
```

`00 DDL.sql` crea el esquema; `01 SP.sql`, los procedimientos; `02 Triggers.sql`, las reglas de persistencia; `03 Inserts.sql`, datos ficticios; y `04 Usuarios.sql`, usuarios de aplicación más las cuentas MySQL `admin` y `usuario`. Esta última cuenta solo tiene `SELECT`; reemplazar las dos claves del archivo temporal antes de ejecutarlo.

No guardar contraseñas reales en Git. La [matriz de usuarios](doc/matriz-usuarios.md) y la [comprobación de permisos MySQL](doc/produccion/permisos.md) describen las acciones y accesos.

### Configurar e iniciar la API

La cadena no se guarda en `appsettings.Development.json`. Definirla localmente en PowerShell, reemplazando los valores entre corchetes:

```powershell
$env:ConnectionStrings__GranET12 = "Server=localhost;Port=3306;Database=bd_GranET12;User ID=[USUARIO];Password=[CLAVE];"
dotnet run --project ProyectoMinimalAPI/Gran_ET12.csproj --launch-profile http
```

En desarrollo, Scalar queda disponible en `http://localhost:5179/scalar/v1` y el documento OpenAPI en `http://localhost:5179/openapi/v1.json`. El proyecto configura OpenAPI y Scalar; no Swagger UI.

### Probar la API con REST Client

Abrir el repositorio en VS Code e instalar la extensión recomendada **REST Client** (`humao.rest-client`). Con la API y MySQL iniciados, abrir [Gran_ET12.http](ProyectoMinimalAPI/Gran_ET12.http) y pulsar **Send Request** sobre la solicitud. El ejemplo usa el perfil `http` y el puerto `5179`; ajustar la dirección si se inicia la API en otro puerto.

Las solicitudes escritas según el [contrato propuesto](doc/Indagacion/contrato-api.md) pueden diferir de las rutas y los DTO implementados. Consultar OpenAPI o los controladores antes de ejecutarlas. Las solicitudes POST modifican la base de datos.

El archivo [Llamadas.http](scripts/Llamadas.http) usa el puerto indicado en `@baseUrl`. El perfil `http` inicia la API en el puerto 5179. Si se usa el puerto 8080, iniciar la API así:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project ProyectoMinimalAPI/Gran_ET12.csproj --no-launch-profile --urls http://localhost:8080
```

Varias solicitudes de ese archivo no incluyen apellido, fecha de nacimiento o jornada, o utilizan una fecha de calendario en lugar de la jornada numérica del modelo. Esas solicitudes reciben `400` hasta que se aporten datos compatibles; no se inventan valores. Los identificadores deben existir en la base y los casos de duplicados requieren ejecutar primero las altas correspondientes. El comentario de puntuación es opcional y admite hasta 500 caracteres. Las plantillas comparten el presupuesto máximo de 100.000.000. Los jugadores con el mismo nombre, apellido y fecha de nacimiento se consideran duplicados según la intercalación de MySQL.

#### Actualizar una base existente

Antes de actualizar, respaldar la base y comprobar que no haya jugadores duplicados por nombre, apellido y fecha de nacimiento; resolverlos si existen. En una base creada antes de estos cambios, agregar la restricción y el comentario una sola vez, y volver a cargar los procedimientos y triggers:

```powershell
$mysql = "C:\xampp\mysql\bin\mysql.exe"
$OutputEncoding = New-Object System.Text.UTF8Encoding($false)
& $mysql --default-character-set=utf8mb4 -u root -p -e "USE bd_GranET12; ALTER TABLE Jugador ADD CONSTRAINT UQ_Jugador_Identidad UNIQUE (Nombre, Apellido, FechaNacimiento); ALTER TABLE Puntuacion ADD COLUMN Comentario VARCHAR(500) NULL;"
Get-Content -Raw -Encoding UTF8 "scripts/01 SP.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
Get-Content -Raw -Encoding UTF8 "scripts/02 Triggers.sql" | & $mysql --default-character-set=utf8mb4 -u root -p
```

Estos comandos también son necesarios después de restaurar un backup anterior. En una base nueva, `00 DDL.sql` ya incorpora ambos cambios. Recargar los scripts reemplaza los procedimientos y triggers existentes.

### Ejecutar pruebas

```powershell
dotnet test ProyectoCore/test/ProyectoCoreTest.csproj
```

Las pruebas de repositorio requieren MySQL iniciado y preparado con los scripts. Para repetir solo los grupos de modelos y servicios que no dependen de la base:

```powershell
dotnet test ProyectoCore/test/ProyectoCoreTest.csproj --filter 'FullyQualifiedName~TestModels|FullyQualifiedName~TestServices'
```

Si una prueba falla, conservar el resultado y corregirlo antes de presentar la etapa.

### Crear y restaurar un backup

El archivo de entrega (`scripts/backup/torneo.sql`) se generó con `mysqldump` desde una base temporal con datos ficticios. Para regenerarlo en Windows, iniciar XAMPP y ejecutar desde PowerShell en la raíz:

```powershell
.\scripts\backup\win\generar_dump_win.bat bd_granet12_restauracion_final_20261020
```

Para probarlo, restaurar el archivo en una base de evaluación:

```powershell
.\scripts\backup\win\restaurar_dump_win.bat bd_GranET12_prueba
```

Comprobar tablas y datos con `SHOW TABLES` y consultas `SELECT COUNT(*)` a `Equipo`, `Jugador` y `Usuario`. Registrar los conteos y el resultado real en [doc/evaluacion/restauracion.md](doc/evaluacion/restauracion.md). No incluir cuentas de MySQL ni credenciales en el backup.

### Estado de entregas y defensa

El documento principal y la reflexión están en [doc/evaluacion/entrega-final.md](doc/evaluacion/entrega-final.md) y [doc/evaluacion/reflexion-final.md](doc/evaluacion/reflexion-final.md). El estado de los hitos está en [doc/evaluacion/entregas.md](doc/evaluacion/entregas.md). La consigna menciona doce endpoints, pero el contrato disponible enumera diez; confirmar las dos operaciones faltantes antes de incorporarlas.
