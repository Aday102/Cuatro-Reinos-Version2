using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using System.Collections.Generic;

public class ColocadorTropas : MonoBehaviour {

    public static bool enCombate;
    private Unidad unidadCogida; // Nos interesa que sea public para que evitar meter la pata desde otro script o desde el inspector.
    public Tablero tablero;
    public Arbitro arbitro;
    private Vector3 posicionOriginal; // Creamos esta variable para que nos recuerde donde estaba la unidad por si la sueltan en un sitio que no se puede vuelve al principio.
    public Tablero banquillo;
    public int maxTropas = 5;
    public Tienda tienda;

    void Awake() {
        enCombate = false; // Conservan su valor de un play a otro.
    }
    void Update() {

        if (enCombate) {
            ComprobarFinal();
            return;
        }


        // El lanzamiento del rayo se coloca en el Update() porque se tiene que revisar en cada fotograma si se ha hecho click.
        // 1. Creación del rayo.
        Ray rayo = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()); // Lo que nos indica donde esta el ratón es el 'Mouse.current.position.ReadValue()'.        
        bool haTocado = Physics.Raycast(rayo, out RaycastHit golpe);
        
        if (Mouse.current.leftButton.wasPressedThisFrame) {
            // 2. Si el rayo choca con algo nos muestra su nombre.
            if (haTocado && golpe.collider.TryGetComponent(out Unidad unidad)) {
                // Si unidad es del equipo 1.
                if (unidad.jugadorAlQuePertenece == 1) {
                    unidadCogida = unidad;
                    posicionOriginal = unidad.transform.position;
                    unidad.GetComponent<Collider>().enabled = false;
                    unidad.GetComponent<NavMeshAgent>().enabled = false;
                    Debug.Log("Cogida: " + unidad.name);
                }
                // Se guarda en unidadCogida y lo muestra.
            }            
        }
        else if (unidadCogida != null) {
            // ---- Bloque de codigo para soltar el personaje ----
            if (Mouse.current.leftButton.wasReleasedThisFrame) { // Avisamos con el 'wasReleasedThisFrame' del momento que soltamos al personaje. 
                Vector3 destino = posicionOriginal;
                if (haTocado) {
                    GameObject casilla = golpe.collider.gameObject;
                    bool esTablero = tablero.casillas.Contains(casilla);
                    bool esBanquillo = banquillo.casillas.Contains(casilla);
                    bool cabe = esBanquillo || !unidadCogida.enBanquillo || ContarTropas() < maxTropas;
                    if (esTablero && !cabe) Debug.Log("Tablero lleno, máximo " + maxTropas + " tropas");

                    if ((esTablero || esBanquillo) && EstaLibre(casilla) && cabe) {
                        destino = casilla.transform.position;
                        destino.y = posicionOriginal.y;
                        unidadCogida.enBanquillo = esBanquillo; // Apuntamos a donde ha quedado si en el banquillo(true) o si en el tablero(false)
                    }
                }
                unidadCogida.transform.position = destino; // Se encarga de colocar la unidad.
                unidadCogida.GetComponent<Collider>().enabled = true;
                unidadCogida.GetComponent<NavMeshAgent>().enabled = true;
                unidadCogida = null;
            }
            else if (haTocado) {
                unidadCogida.transform.position = new Vector3(golpe.point.x, 1f, golpe.point.z);
            }
        }
        else if (Mouse.current.rightButton.wasPressedThisFrame) {
            if (haTocado && golpe.collider.TryGetComponent(out Unidad vendida)) {
                if (vendida.jugadorAlQuePertenece == 1) {
                    tienda.Vender(vendida);
                }
            }
        }

        else if (Keyboard.current.spaceKey.wasPressedThisFrame) {
            EmpezarCombate();
        }
    }
    // ---- Definimos el metodo EstaLibre() ----
    public bool EstaLibre(GameObject casilla) { // Devuelve true o false dependiendo de si esta libre o no
        float mitad = tablero.separacion / 2f;

        foreach (Unidad u in arbitro.equipoAzul) { // Repasamos todas las unidades 1 a 1.
            if (u == unidadCogida) continue;
            // Calculamos cuanto se separada de largo y ancho del centro de la casilla.
            float distanciaX = Mathf.Abs(u.transform.position.x - casilla.transform.position.x);
            float distanciaZ = Mathf.Abs(u.transform.position.z - casilla.transform.position.z);
            // Si la tenemnos cerca en las 2 direcciones, esta dentro.
            if (distanciaX < mitad && distanciaZ < mitad) return false;
        }
        return true;
}
    // ---- Definimos el metodo MostrarCasillas() y EmpezarCombate() ----
    void MostrarCasillas(bool visibles) { // Recorre nuestra lista cambiando true y false.
        foreach (GameObject casilla in tablero.casillas) {
        casilla.SetActive(visibles);
    }}

    public void EmpezarCombate() {
        if (enCombate) return;
        foreach (Unidad u in arbitro.equipoAzul) u.GuardarPosicion();
        foreach (Unidad u in arbitro.equipoRojo) u.GuardarPosicion();
        MostrarCasillas(false);
        enCombate = true;
    }

    // ---- Definimos los metodos de TodosMuertos(), ComprobarFinal(), TerminarCombate() ----
    bool TodosMuertos(List<Unidad> equipo) { // Repasa los equipos verificando si queda alguno vivo
    foreach (Unidad u in equipo) {
        if (!u.enBanquillo && !u.EstaMuerto()) return false;
    }
        return true;
    }

    void ComprobarFinal() { // Se queda comprobando si ya hay algún equipo caido.
        if (IsInvoking(nameof(TerminarCombate))) return;

        if (TodosMuertos(arbitro.equipoAzul) || TodosMuertos(arbitro.equipoRojo)) {
            Invoke(nameof(TerminarCombate), 2f);
        }
    }

    void TerminarCombate() { // Nos devuelve a la fase de preparación y enciende la rejilla.
        enCombate = false;
        foreach (Unidad u in arbitro.equipoAzul) u.Restaurar();
        foreach (Unidad u in arbitro.equipoRojo) u.Restaurar();
        MostrarCasillas(true);
    }
        
    int ContarTropas() {
        int total = 0;
        // Recorre arbitro.equipoAzul y suma 1 por cada unidad que NO esté en el banquillo
        foreach (Unidad u in arbitro.equipoAzul){
            if (!u.enBanquillo) total++;
        }
        return total;
    }

}