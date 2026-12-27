<img width="951" height="479" alt="изображение" src="https://github.com/user-attachments/assets/5d31faad-eb3d-4f95-9da0-1822f7d854e7" />

Работает посредством врапа WinAPI в C#, взаимодействует через два файла: Враппер ВинАПИ и парс процессов и реализация через Core в котором происходит их выборка, поиск и удаление.
Взаимодействие с программой осуществляется через UI, также написанном на шарпе.

* **`WinApiProcProvider` (Враппер WinAPI):** Работа с ядром Винды (`CreateToolhelp32Snapshot`, `OpenProcess`, `TerminateProcess`), запрашивает привилегии (`SeDebugPrivilege`) и собирает данные о процессах, времени их запуска и в т.ч. загруженных DLL-модулях.
* **`TMCore` (Ядро):** строит семью процессов (`PID` / `ParentPid`), производится фильтрация по именам, защита критических процессов встроенная и происходит через (`SafeTrigger`).
* **`TMWinForms` (UI):** оболочка
  
Наглядная схема исполнения:
<img width="825" height="731" alt="изображение" src="https://github.com/user-attachments/assets/aaaa4694-1619-466f-9e9f-72e0e91b7c93" />
