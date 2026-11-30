# AI_PROCESS

30 de noviembre de 2026

Este es el documento principal del proceso realizado con la IA y su uso durante la ejecucion de este proyecto, como se uso, de que modos y que tal fue el proceso

## Herramientas de IA

- Claude como asistente principal.
- Claude Docs para redactar este documento.
- Chat GPT para consultas de aprendizaje.

Escogi esas herraminetas por que considero que son las mas solidas y con mayor capacidad de analisis que me permitira implementar de una forma mas practica a mi proyecto al igual que ejecucion desde extensiones o desde consola de cmd.

## Stack tecnológico elegido

Elegi ASP.NET Core con PostgreSQL y Vue 3 en lugar de Java con Spring Boot, FastAPI, Angular o React porque siento que al ser el stcak principal que manejo en este momento, me facilitaria el desarrollo al tener en cuenta que el requerimiento ya inicialmente requeria un aprendizaje de la tematica a trabajar, opte por este stack para asi poder apropiarme aun mas con el codigo y el desarrollo que implementaria

- Lo que gane con esta eleccion: optimizar tiempos en ejecucion y procesos, que ya con mis conocimientos sobre estas tecnologias me ayudaron a implementarlo
- Lo que me costo o deje de lado: el reforzar las tecnologias recomendadas, para de este modo hacerlo mas fiel al documento

## Prompts enviados

Prompts utilizados

- Hi, ayudame a revisar el ultimo documento que tengo en descargas, el alcance y el progreso que llevo hasta el momento, valida que no este generando code smells, ni riesgos en el codigo que mas adelante me compliquen las pruebas unitarias o el paso por deepsource local
- ayudame a terminar de crear las pruebas unitarias y validar si las existentes estan correctas, actualmente pasan en verde pero si se pueden reforzar estaria perfecto
- despliega en local
- salen errores (con el error de Vite sobre ./estilos/principal.css pegado) ayudame a validar si me quedo algun parametro mal ejecutado y en que punto
- (pegado) bloqueo de CORS en http://localhost:5000/api/proyectos tengo un error con CORS en una llamada al api, pero lo tengo bien estandarizado ayudame a ver que paso
- ayudame a validar que mi desarrollo cumpla completamente con lo solicitado en el pdf y si hay errores dime para corregirlos
- ayudame a generar una documentacion de lo que he desarrollado, de una forma humana, sin necesidad de añadir iconos, o encabezados o demas, algo muy sencillo para poder guiarme y/o copiar en donde requiero

Prompts enviados a ChatGPT:

- Quiero que me ayudes a explicarme la metodologia de valor ganado, en que consiste que abarca, de que modo se implementa y demas
- quiero que me ayudes a explicarme que es EVM en indicadores, que funcion cumplen y si son similares a unos indicadores normales en estadistica
- dame una idea como abarcarias una app o un sitio web que calcule de manera automatica los analisis de valor ganado con graficos y demas
- que diferencia hay entre CV y CPI
- por que CV y SV dan iguales en los casos?
- dame una clarificacion sobre todos los indicadores y que funcion exacta cumple cada uno de ellos
- ¨imagen¨ ayudame a validar si este ejemplo que hice cumple con lo que se entiende por le valor ganado sus indicadores y demas

## Cómo aprendí EVM

antes de ejecutar codigo decidi indagar con la IA sobre conceptos que no entendia o no aplicaba de una manera correcta

y para finalizar ya directamente aplique un ejemplo a mano y valide que todo fuera correcto para de eset modo asegurar el entendimiento completo

## Dos decisiones donde no seguí a la IA

| Decisión | Qué hizo o propuso la IA | Qué decidí yo |
| --- | --- | --- |
| Declarar que funcionaba | La IA anunció varias veces que el sistema estaba completamente funcional mientras el backend devolvía error 500 | No lo acepte, valide de principio a fin el proceso y se detectaron errores en el backend que requirio ajuste de modelos o mapeo de datos que no se ejecutaban de manera correcta |
| Etiqueta VG en el gráfico | La IA rotuló el valor ganado como VG en la comparativa | Note que el PDF dice EV, pedi validar contra el documento y genere la correccion pertinente en codigo |

tome estas decisiones debido a que como desarrollador debia encargarme de validar de forma propia cada uno de los procesos en mi desarrollo asi asegurando su funcionamiento debido a que pese a pedir valdiaciones pude notar que en ocasiones se afirmaban cosas que no eran del todo ciertas asi que se procedio a corregir esto y optimizar de forma correcta la toma de decisiones.

## Verificación de cálculos

El 30 de noviembre de 2026 medí en el repositorio: pasan 71 pruebas, con cobertura de línea de 98,8 % sobre el backend y 100 % en las clases de servicios y cálculo. Las pruebas comparan contra resultados calculados a mano, no contra valores copiados de la salida del código.

Hallazgos durante la validación que me mostraron que los números importan más que el código compilando:

- La primera versión devolvía CPI = 0 cuando AC era cero y EAC = 0, lo que hacía que VAC fuera igual al presupuesto completo. Ahora esos casos devuelven "sin dato" y las pruebas lo exigen.
- El panel calculaba el costo real consolidado como CV + EV; lo correcto es EV − CV. Con los datos de ejemplo da 61.000, que coincide con la suma de los AC de las actividades.
- El gráfico rotulaba el valor ganado como VG en lugar de EV, que es el término del PDF.

Casos borde cubiertos por las pruebas: AC igual a cero, avance real igual a cero, avance planificado igual a cero, proyecto sin actividades, CPI y SPI exactamente iguales a 1, y proyecto de una sola actividad que debe coincidir con su consolidado.

Como comprobe que los numeros tienen sentido, no solo que el codigo corre:

- realice el calculo a mano con una hoja de excel en la cual valide todo el proceso con calculos definidos ya en la hoja de excel que me permitio determinar que en diferentes pruebas los resultados eran los esperados asi asegurando consistencia en cada uno de los procesos que corre el sitio y lo que se espera de el

## Decisión de arquitectura independiente

Tome dos decisiones de arquitectura propias. Estas son las alternativas que tenia y por que las elegi.

Decision 1: la logica de negocio vive en servicios y los controladores solo traducen a codigos HTTP

- Alternativas que tenia: poner los calculos y las validaciones directamente en los controladores.
- Por que elegi esta: el PDF pide que la logica no viva en los controladores y asi el calculo EVM se puede probar sin levantar la API ni la base de datos.
- Que gano: pruebas unitarias simples sobre la calculadora y los servicios, controladores cortos y faciles de leer, y un solo lugar donde corregir un calculo cuando cambia.
- Que costo tiene: mas archivos y una capa mas que seguir al leer el codigo.

Decision 2: las pruebas estan en un proyecto aparte del backend

- Alternativas que tenia: dejar las pruebas dentro de la carpeta del backend.
- Por que elegi esta: cuando las pruebas estaban dentro del backend la API dejo de compilar, porque el proyecto no tenia las librerias de prueba.
- Que gano: la API se compila y se publica sin codigo ni paquetes de prueba, las pruebas de integracion levantan la API completa con una base de datos en memoria, y las pruebas y su cobertura se ejecutan por separado.
- Que costo tiene: hay que mantener un proyecto mas y referenciar el backend desde las pruebas.

## Reflexión honesta

Lo que observe durante el ejercicio:

- Construi la interfaz antes de fijar y probar el calculo EVM, y varios errores de numeros aparecieron despues.
- la IA permitio optimizar tiempo en busqueda de errores y proposicion de soluciones que impacto en tiempos de depuracion de una forma eficaz

Si repitiera el ejercicio:

- Lo que repetiria: aprender EVM antes de programar, resolviendo a mano un ejemplo en una hoja de calculo y comparandolo con el sistema; usar la IA para depurar errores y proponer soluciones; mantener la logica en servicios y las pruebas en un proyecto aparte.
- Lo que haria diferente: contrastar el PDF punto por punto desde el inicio y no al final, porque de este modo se descarta posibles fallas al final; fijar y probar el calculo EVM antes de construir la interfaz; y trabajar con ramas y commits por funcionalidad desde el primer dia.
- Lo que no haria: dar por bueno un mensaje de que todo funciona sin abrir la aplicacion en el navegador, porque en varias ocasiones la IA lo afirmo mientras el backend devolvia errores.
- Lo que aprendi sobre trabajar con IA: acelera la depuracion y la escritura de codigo, pero sus resultados se validan con calculos propios y con el documento de requisitos, no con lo que ella dice sobre su propio trabajo.
