# ExamenUH

Sistema de exámenes en ASP.NET Web Forms (.NET Framework 4.7.2) con SQL Server. Proyecto de Programación II, UH.

Integrantes: Mauricio Rodríguez e Ismael Ruiz

## Cómo ejecutar

1. Abrir `ExamenDB.sql` en SQL Server Management Studio y ejecutarlo completo (F5). Crea la base `ExamenDB`, las tablas, los procedimientos almacenados y las 20 preguntas. Si la base ya existe, la borra y la vuelve a crear.
2. Abrir `ExamenUH.slnx` en Visual Studio.
3. Si el servidor no es `.\SQLEXPRESS`, cambiar la cadena de conexión `conexion` en `ExamenUH/Web.config`.
4. Ejecutar con IIS Express (F5). La página de inicio es el login.

Usuarios de prueba:

* Administrador: admin@uh.ac.cr / Admin123
* Estudiante: ana@uh.ac.cr / Estudiante123
* Estudiante: luis@uh.ac.cr / Estudiante123

## Diagrama de capas

```
CapaPresentacion   páginas .aspx, Site.Master y css/Estilos.css
       |
       v
CapaLogica         validaciones, calificar el examen, decidir si aprueba
       |
       v
CapaDatos          DBconn y procedimientos almacenados
       |
       v
SQL Server         ExamenDB

Entidades          clases Cls_ que representan las tablas.
                   Las usan las tres capas para pasarse los datos.
```

Cada capa solo llama a la de abajo: las páginas llaman a la capa lógica, la capa lógica llama a la capa de datos y solo la capa de datos abre conexiones.

## Decisiones de diseño

1. **La sesión en lugar de variables static.** El código base guardaba la pregunta actual y los puntos en variables static, que son las mismas para todos los usuarios del sitio. Si dos personas hacían el examen al mismo tiempo, se mezclaban. Ahora el intento y la pregunta actual se guardan en `Session`, que es distinta para cada usuario.
2. **Las respuestas se guardan en la base y la nota se calcula al final.** Cada respuesta se guarda en la tabla `IntentoRespuesta`, cuya llave primaria es (IdIntento, IdPregunta). Así una pregunta solo puede tener una respuesta por intento: si el estudiante la cambia, se actualiza. La nota no se va sumando con los clics. Se calcula una sola vez al finalizar, con lo que quedó guardado, y el intento queda marcado como finalizado. Por eso no se pueden sumar puntos repitiendo acciones en el navegador.
3. **Las entidades van en su propia carpeta.** Las clases `Cls_` solo tienen propiedades, sin lógica ni SQL. Las tres capas las usan para pasarse los datos, así que no pertenecen a ninguna capa en especial. Si estuvieran en la capa de datos, la presentación tendría que conocer esa capa.
4. **La clave se guarda como hash SHA-256.** En la tabla `Usuario` solo está el hash de la clave. En el login se calcula el hash de lo que escribe el usuario y el procedimiento compara un hash con otro. Si el login falla, el mensaje no dice si fue el correo o la clave.
5. **Las opciones de cada pregunta salen de la base.** En lugar de cuatro RadioButton fijos, la pregunta usa un `RadioButtonList` que se llena con las opciones que tenga en la base. Por eso puede haber preguntas de 2, 3 o 4 opciones sin cambiar el código. La regla de una sola respuesta correcta se revisa en la capa lógica, y la base también la asegura con un índice único filtrado.

## Declaración de uso de IA

Usamos Claude (Anthropic) para ayudarnos en ciertas parte que se nos complican. Nos apoyamos en ella sobre todo en lo que no habíamos trabajado en el proyecto: el login con la clave en hash, el manejo de la sesión, la protección de las páginas por rol, la redacción del README y del documento de hallazgos, y la preparación de las preguntas de la base de datos.

