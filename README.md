# Detective de mascotas

Prototipo de geografía para Unity 6.3 LTS (6000.3.25f1).

Abre esta carpeta desde Unity Hub. En el panel Project, abre la escena `Assets/Detective.unity` y pulsa Play.

## Qué probar

- El catálogo cubre 51 destinos, con los microestados, Kosovo, Chipre y países transcontinentales incluidos. Cada salto cruza una frontera terrestre o un enlace marítimo marcado. Los cuatro enlaces marítimos son Islandia–Dinamarca, Reino Unido–Francia, Malta–Italia y Chipre–Grecia.
- El mapa muestra el país de partida y dibuja cada tramo confirmado. Una línea discontinua indica un cruce marítimo. Los microestados demasiado pequeños para esta escala se dibujan como puntos. Los contornos simplificados proceden de [Natural Earth](https://www.naturalearthdata.com/) mediante [world-atlas](https://github.com/topojson/world-atlas).
- Los casos alternan entre Bruma (perro), Tinta (gata), Púa (erizo), Junco (capibara) y Nube (elefante). Las cinco mascotas aparecen antes de que se vuelva a barajar el reparto.
- Las pistas van de detalles geográficos o culturales a referencias reconocibles. La capital solo aparece con cinco pistas.
- El primer caso tiene un salto y tres pistas. Cada rescate suma un salto y resta una pista al siguiente caso. Cada fuga resta un salto y añade una pista. Los límites son de uno a cinco saltos y de una a cinco pistas.
- Si aciertas un salto intermedio, la persecución sigue desde ese país. Un fallo en cualquier salto termina el caso y corta la racha. El rescate al final de la ruta suma 100 puntos y el combo añade 50 por captura consecutiva hasta un máximo de 300 por rescate.

## WebGL

En Unity, usa **Detective → Compilar WebGL**. El resultado se escribe en `Builds/WebGL`. **Detective → Compilar y probar WebGL** abre el resultado a través del servidor local de Unity.

Para itch.io, comprime el contenido de `Builds/WebGL` con `index.html` en la raíz y marca el archivo como juego que se ejecuta en el navegador.
