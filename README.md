# DemoSignalR

> Projeto de estudo e testes de **WPF + SignalR** com comunicação em tempo real entre cliente e servidor.

---

## Descrição

Este projeto tem como objetivo demonstrar o uso do **SignalR** em aplicações desktop WPF, permitindo comunicação **bidirecional em tempo real** entre múltiplos clientes e a API.  
O projeto inclui funcionalidades como:

- Chat em tempo real entre clientes.
- Grupos específicos (por organização) com envio e recebimento de mensagens.
- DataGrid atualizado em tempo real.
- Possibilidade de abrir múltiplas instâncias do cliente para testes simultâneos.
---

## Estrutura do projeto

### **API (Servidor SignalR)**

- **Hubs**
  - `ChatHub`: envia e recebe mensagens em tempo real entre todos os clientes.
  - `OrganizacaoHub`: gerencia grupos por ID de organização, permitindo que mensagens sejam enviadas apenas para clientes de um grupo específico.
  - `DataGridHub`: adiciona e lista dados para todos os clientes, permitindo atualização de DataGrid em tempo real.

- **Endpoints**
  
  Registrados via `MapHub` no `Program.cs`:
  
  ```csharp
  endpoints.MapHub<ChatHub>("/chatHub");
  endpoints.MapHub<OrganizacaoHub>("/organizacaoHub");
  endpoints.MapHub<DataGridHub>("/DataGridHub");
  ```

  ## Como rodar o projeto

1. Abra a solução no Visual Studio.  
2. Execute **primeiro a API** (`SignalR.API`) para iniciar o servidor SignalR.  
3. Em seguida, execute a **aplicação WPF** (`SignalR.Client`).  
4. Teste o envio de mensagens, grupos e DataGrid em tempo real.  
5. Para múltiplas janelas, utilize os botões "Abrir nova instância" nas telas.  

## Exemplo de uso

Obs: Para acessar as outras funcionalidades entre no menu **Opções** da aplicação:
<img width="816" height="725" alt="image" src="https://github.com/user-attachments/assets/8f6f55d2-63f5-4bc7-9540-524617d2fc2b" />


1. Abra **MainWindow** e envie mensagens.  
   - Abra **mais de uma instância** para testar comunicação entre clientes.
   <img width="1638" height="730" alt="image" src="https://github.com/user-attachments/assets/5051d162-aaab-44ce-ab66-41b9bfcc0c53" />


2. Abra **Organizacao**, entre em um grupo e veja as mensagens isoladas por grupo.  
   - Abra múltiplas instâncias, entre no mesmo grupo e observe a atualização em tempo real.
   <img width="998" height="689" alt="image" src="https://github.com/user-attachments/assets/f0042046-fafa-4de5-9d55-a79d3fdd2bb9" />


3. Abra **DataGridTempoReal**, adicione usuários e veja a atualização automática em todas as instâncias.  
   - Abra várias instâncias para testar o envio de listas e atualização do DataGrid em tempo real.
   <img width="1315" height="691" alt="image" src="https://github.com/user-attachments/assets/7bec8a85-127d-46b8-8342-a176001c7a74" />

