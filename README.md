# ChatOrcozol

ASP.NET Web Forms chat system built for company-to-client support. The app gives operators a multi-chat console while clients join through a lightweight login. It stores chat history, tracks active rooms, and provides a simple file-upload hook for attachments.

## Why this project stands out
- Real production scenario: a support chat between company agents and clients with identity validation.
- End-to-end: UI, server-side messaging, persistence, and session management are all implemented.
- Clear separation of concerns: `BusinessLayer` for chat logic, `DataLayer` for logging, and Web Forms pages/controls for UI.

## Key features
- Multi-chat operator console with dynamic chat windows.
- Client onboarding with CPF/CNPJ + email validation.
- Presence tracking and active room assignment.
- Message history stored in SQL Server.
- AJAX polling for near-real-time updates.
- Optional file upload endpoint for attachments.

## Architecture overview
This is a classic Web Forms app with a layered design:
- **Presentation**: `.aspx` pages + `UserControls/chatControl.ascx`.
- **Service layer**: `OnlineUserHandler.asmx` exposes AJAX endpoints for the front-end.
- **Business layer**: `BusinessLayer/*` manages chat sessions, rooms, and user state.
- **Data access**: LINQ to SQL (`dbChat.dbml`) + `dbChatDataContext` for persistence.
- **State management**: application-wide in-memory lists (online users, chats, room mapping) combined with session state.

### Request/data flow (high level)
1. Client or operator logs in.
2. Browser calls `OnlineUserHandler.asmx` via AJAX.
3. Server updates in-memory state and persists chat messages to SQL.
4. Polling updates the UI every few seconds.

## Tech stack
- ASP.NET Web Forms (.NET Framework 4.0)
- C# + LINQ to SQL
- ASMX web services for AJAX endpoints
- jQuery 1.7.1 + custom JavaScript
- AjaxControlToolkit (AsyncFileUpload)
- SQL Server (chat history, rooms, client records)

## Data model (core tables)
Defined in `chatOrcozol/dbChat.dbml`:
- `tbCliente`: client identity (name, email, CPF/CNPJ).
- `tbSala`: chat rooms and operator assignment.
- `tbChatHistorico`: message history and participants.

## Notable implementation details
- **Multi-chat operator UI**: `script/home/MultiChat.js` builds chat windows on demand and throttles to a max of 3 concurrent chats.
- **Presence + routing**: `Global.asax.cs` initializes application-wide collections used to track online clients, active rooms, and routing between users.
- **Chat persistence**: `BusinessLayer/Cs_Chat.cs` saves messages and loads history by room or client.
- **Logging**: `DataLayer/Logger.cs` writes diagnostic logs to `Logs/`.

## Local setup (high level)
1. Open `chatOrcozol.sln` in Visual Studio.
2. Configure connection strings in `chatOrcozol/Web.config`.
3. Ensure SQL Server has the `ChatOrcozol` database with tables from `dbChat.dbml`.
4. Run the project (IIS or IIS Express).

## Public repo note (important)
Before publishing, replace any hard-coded connection strings or internal IPs found in:
- `chatOrcozol/Web.config`
- `chatOrcozol/Index.aspx`

## Folder guide
- `chatOrcozol/BusinessLayer`: chat logic, sessions, and room management.
- `chatOrcozol/DataLayer`: logging utilities.
- `chatOrcozol/script`: client-side AJAX polling and UI logic.
- `chatOrcozol/UserControls`: reusable UI components.
- `chatOrcozol/hidden`: file upload endpoint (AsyncFileUpload).
