## Project Structure

```shell
TodoApp/
│
├── Program.cs
│
└── src/
    ├── Models/
    │   └── Todo.cs
    │
    ├── Interfaces/
    │   ├── IMenuOptions.cs
    │   └── ITodo.cs
    │   └── ITodoService.cs
    │
    ├── Enums/
    │   └── TodoStatus.cs
    │
    ├── Repositories/
    │   └── TodoRepository.cs
    │
    ├── Services/
    │   └── Service.cs
    │
    ├── Widgets/
    │   └── ChartWidget.cs
    │   └── PanelWidget.cs
    │   └── SpinnerWidget.cs
    │   └── StatusMsgWidget.cs
    │   └── TableWidget.cs
    │
    ├── Prompts/
    │   └── UserPrompt.cs
    │
    └── Screens/
        ├── MainScreen.cs
        └── TodoScreen.cs
```

### Main flow

```shell
Program.cs
   ↓ (Punto de arranque)
MainScreen ->
   ↓ (Controlador de navegación principal)
TodoScreen
   ↓ (Controlador de interacción específica)
TodoService
   ↓ (Lógica de negocio)
TodoRepository
   ↓ (Acceso a datos / persistencia)
```

### Description

#### `Program.cs`

- Punto de entrada.
- Instancia dependencias.
- Conecta las capas.
- No debería contener lógica.

#### `MainScreen`

Maneja la navegación del menú principal y el flujo general de la app.

- Maneja la navegación del menú principal.
- Decide a qué pantalla ir.
- Controla el flujo general.

#### TodoScreen

- Maneja interacción específica del módulo Todo.
- Recoge datos.
- Renderiza tablas/paneles.
- Llama al servicio.
- No contiene reglas de negocio.

#### TodoService

- Maneja la lógica del negocio
- Contiene reglas del caso de uso.
- Valida.
- Orquesta repositorio.
- No sabe nada de UI.

#### TodoRepository

- Guarda y recupera datos.
- No sabe nada de UI.
- No sabe nada de reglas de negocio.
