using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuPrincipalController : MonoBehaviour
{
    public UIDocument uiDocument;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var root = uiDocument.rootVisualElement;

        Button modoInfinito = root.Q<Button>("ModoInfinitoButton");

        modoInfinito.clicked += () =>{
            SceneManager.LoadScene("Game");
        };

        Button sair = root.Q<Button>("ExitButton");

        sair.clicked += () =>
        {
        Application.Quit();
        };

    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
