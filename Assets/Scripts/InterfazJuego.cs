using UnityEngine;
using UnityEngine.UIElements;

public class InterfazJuego : MonoBehaviour {
    public int oro = 10;
    private Label labelOro;
    private Button botonCombate;
    public Arbitro arbitro;

    void OnEnable() {
        VisualElement raiz = GetComponent<UIDocument>().rootVisualElement;
        
        // Buscamos el Label y el boton
        labelOro = raiz.Q<Label>("labelOro");
        botonCombate = raiz.Q<Button>("botonCombate");
        
        labelOro.text = "Oro: " + oro;
        botonCombate.clicked += AlPulsarCombate;


    }

    void AlPulsarCombate(){
        // Cuando se pulsa el boton le pedimos al arbitro que inicie el combate.
        arbitro.IniciarCombate();
        
    }

    void OnDisable(){
        botonCombate.clicked -= AlPulsarCombate;
    }

    public void CambiarOro(int cantidad) {
        // Sumamos la cantidad a oro y actualizamos el texto de labelOro
        oro += cantidad;
        labelOro.text = "Oro: " + oro;
    }

    public void Escribir(string cartel, string texto) {
        GetComponent<UIDocument>().rootVisualElement.Q<Label>(cartel).text = texto;
    }

    public void MostrarFinal(string texto) {
        Escribir("labelFinal", texto);
        GetComponent<UIDocument>().rootVisualElement.Q<Label>("labelFinal").style.display = DisplayStyle.Flex;
    }
}
