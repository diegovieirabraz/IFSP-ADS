## Endpoints

|Verbo|Rota|Descrição|
|-|-|-|
|POST|`/api/v1/auth/login`|Login → devolve token JWT (só usuário **ativo**)|
|GET|`/api/v1/usuarios`|Lista usuários|
|GET|`/api/v1/usuarios/{id}`|Usuário por id|
|POST|`/api/v1/usuarios`|Cria usuário (`nome`, `senha`, `status`)|
|PUT|`/api/v1/usuarios/{id}`|Atualiza (`senha` opcional: vazia = mantém)|
|DELETE|`/api/v1/usuarios/{id}`|Exclui (bloqueia se tiver produtos vinculados)|
|GET|`/api/v1/produtos` (`?ativo=true`)|Lista produtos|
|GET|`/api/v1/produtos/{id}`|Produto por id|
|POST|`/api/v1/produtos`|Cria (`nome`, `preco`, `status`)|
|PUT|`/api/v1/produtos/{id}`|Atualiza (inclui ativo ↔ inativo)|
|DELETE|`/api/v1/produtos/{id}`|Exclui|

Todos, exceto o login, exigem o cabeçalho `Authorization: Bearer <token>`.

## 

