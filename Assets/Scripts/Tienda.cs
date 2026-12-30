using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class Tienda : MonoBehaviour {
    public List<Unidad> catalogo = new List<Unidad>();
    private Button[] cartas = new Button[3];
    private Unidad[] ofertas = new Unidad[3];
    private Button botonRefrescar;
    public InterfazJuego interfaz;
    public Arbitro arbitro;
    public Tablero banquillo;

    void OnEnable() {
        VisualElement raiz = GetComponent<UIDocument>().rootVisualElement;

        for (int i = 0; i < 3; i++) {
            cartas[i] = raiz.Q<Button>("carta" + i);
            int indice = i;
            cartas[i].clicked += () => Comprar(indice);
        }
        // 1. Busca botonRefrescar y apúntale el método Refrescar
        botonRefrescar = raiz.Q<Button>("botonRefrescar");
        botonRefrescar.clicked += Refrescar;

        Refrescar();
    }

    void OnDisable() {
        // 2. Desapunta Refrescar
        botonRefrescar.clicked -= Refrescar;
    }

    void Refrescar() {
        for (int i = 0; i < 3; i++) {
            int numero = Random.Range(0, catalogo.Count);
            ofertas[i] = catalogo[numero];
            cartas[i].SetEnabled(true);
            // 3. Pon en cartas[i].text el nombre y el coste de la oferta
            cartas[i].text = ofertas[i].datos.nombre + ", " + ofertas[i].datos.costeOro;

        }
    }

    GameObject BuscarHueco() {
        foreach (GameObject casilla in banquillo.casillas) {
            if (arbitro.colocador.EstaLibre(casilla)) return casilla;
        }
        return null;
    }

    void Comprar(int indice) {
        if (ColocadorTropas.enCombate) return;

        Unidad oferta = ofertas[indice];
        // 2. Si interfaz.oro es menor que el coste: Debug.Log("No hay oro suficiente") y return
        if (interfaz.oro < oferta.datos.costeOro) {
            Debug.Log("No hay oro suficiente.");
            return;
        }
        GameObject casilla = BuscarHueco();
        // 3. Si casilla es null: Debug.Log("Banquillo lleno") y return
        if (casilla == null){
            Debug.Log("Banquillo lleno");
            return;
        }

        interfaz.CambiarOro(-oferta.datos.costeOro);

        Vector3 posicion = casilla.transform.position;
        posicion.y = 0.5f;
        Unidad nueva = Instantiate(oferta, posicion, Quaternion.identity);
        nueva.jugadorAlQuePertenece = 1;
        nueva.enBanquillo = true; // Indicamos que la nueva unidad comienza desde el banquillo.
        arbitro.equipoAzul.Add(nueva);
        cartas[indice].SetEnabled(false);
    }
    public void Vender(Unidad unidad) {
        interfaz.CambiarOro(unidad.datos.costeOro); //Devolvemos el coste de la unidad al jugador.
        arbitro.equipoAzul.Remove(unidad); // La quitamos de arbitro para que su casilla no cuente como ocupada.
        Destroy(unidad.gameObject); //Destruye su gameObject


    }
}