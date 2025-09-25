\# Simulación de Historial de Navegación



\#Autor:Pedro Hernandez Rivera



Este proyecto en \*\*C#\*\* implementa una simulación básica de un historial de navegación utilizando las estructuras de datos \*\*Stack (pila)\*\* y \*\*Queue (cola)\*\*.  

Permite al usuario interactuar mediante un menú en consola para visitar páginas, retroceder, manejar una lista de espera, visualizar y borrar historiales.



---



\## Estructura del Proyecto

\- `Program.cs`: Contiene la lógica principal del programa y la función `SimulacionHistorial()`.



---



\## Funcionalidades Principales



\### Menú de Opciones

El programa despliega un menú con las siguientes acciones:



1\. \*\*Visitar nueva página\*\*  

&nbsp;  - Solicita al usuario un URL y lo agrega al historial (usando `Stack`).

&nbsp;  - La página más reciente siempre queda en la cima del historial.



2\. \*\*Ir atrás\*\*  

&nbsp;  - Permite retroceder a la página anterior eliminando la actual (`Pop` en `Stack`).

&nbsp;  - Muestra la nueva página activa si existe.



3\. \*\*Agregar página a la lista de espera\*\*  

&nbsp;  - Permite guardar un URL en una cola (`Queue`).

&nbsp;  - Las páginas se agregan al final de la lista de espera.



4\. \*\*Visitar siguiente página en la lista de espera\*\*  

&nbsp;  - Toma la primera página en la lista (`Dequeue` en `Queue`) y la visita automáticamente, añadiéndola al historial.



5\. \*\*Ver historial\*\*  

&nbsp;  - Muestra todas las páginas visitadas (contenido del `Stack`).



6\. \*\*Ver lista de espera\*\*  

&nbsp;  - Muestra todas las páginas que están en espera (contenido del `Queue`).



7\. \*\*Borrar historial\*\*  

&nbsp;  - Elimina todas las páginas almacenadas en el historial.



8\. \*\*Borrar lista de espera\*\*  

&nbsp;  - Elimina todas las páginas almacenadas en la lista de espera.



9\. \*\*Salir\*\*  

&nbsp;  - Finaliza la ejecución del programa.



---



\## Tecnologías Utilizadas

\- Lenguaje: \*\*C#\*\*

\- Librerías:

&nbsp; - `System`

&nbsp; - `System.Collections.Generic` (para `Stack<T>` y `Queue<T>`)



---



\## Conceptos Clave



\- \*\*Stack (Pila)\*\*  

&nbsp; - Sigue la regla \*\*LIFO\*\* (Last In, First Out).  

&nbsp; - Ideal para implementar el \*\*historial de navegación\*\*: la última página visitada es la primera en salir al retroceder.



\- \*\*Queue (Cola)\*\*  

&nbsp; - Sigue la regla \*\*FIFO\*\* (First In, First Out).  

&nbsp; - Útil para la \*\*lista de espera de páginas\*\*: la primera en entrar es la primera en ser visitada.



---



\## Ejecución



\### Paso 1: Clonar o descargar el proyecto

Si está comprimido en un `.zip`, descomprímelo en una carpeta de tu preferencia.



\### Paso 2: Abrir en tu entorno de desarrollo

\- Puedes usar \*\*Visual Studio\*\* o \*\*Visual Studio Code\*\* con la extensión de C#.



\### Paso 3: Compilar y ejecutar

En la terminal:

```bash

dotnet run













