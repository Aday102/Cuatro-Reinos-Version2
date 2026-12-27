using UnityEngine;
using System.Collections.Generic;

public class Tablero : MonoBehaviour {
    public int filas = 10;
    public int columnas = 9;
    public GameObject casillaPrefab;
    public float separacion = 1.1f; // Creamos la variable separación para que solamente se cambie en 1 solo sitio
    public List<GameObject> casillas = new List<GameObject>(); // Sintaxis --> tipo List< tipo_dato > nombreLista = new List<tipo_dato>();
    void Start() {


        for (int fila = 0; fila < filas; fila++) {
            for (int columna = 0; columna < columnas; columna++){
                float x = columna * separacion - (columnas - 1) * separacion / 2f;
                float z = fila * separacion - (filas - 1) * separacion / 2f;
                Vector3 posicion = transform.position + new Vector3(x, 0.01f, z);

                GameObject nuevaCasilla = Instantiate(casillaPrefab, posicion, Quaternion.identity, transform); // Colocamos el instantiate dentro de una variable para guardarla en la lista.
                casillas.Add(nuevaCasilla); // Añadimos la casilla a la lista.
            }
        }
    }



}
