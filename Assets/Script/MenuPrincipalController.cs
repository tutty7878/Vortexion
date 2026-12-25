using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuPrincipalController : MonoBehaviour
{
    public UIDocument uiDocument;

    private VisualElement root;
    private VisualElement menuOptions;
    private VisualElement settingsPanel;
    private VisualElement abaGeral, abaVideo, abaControles, abaAudio, abaAcessibilidade;
    private List<Vector2Int> resolucoes = new List<Vector2Int>();

    void Start()
    {
        root = uiDocument.rootVisualElement;

        ConfigurarMenu();
        ConfigurarOpcoes();
        ConfigurarAbas();
        ConfigurarGeral();
        ConfigurarVideo();
        ConfigurarControles();
        ConfigurarAudio();
        ConfigurarAcessibilidade();
    }

    // ---------- Menu principal ----------
    void ConfigurarMenu()
    {
        menuOptions = Buscar<VisualElement>("MenuOptions");
        Buscar<Button>("ModoInfinitoButton").clicked += () => SceneManager.LoadScene("Game");
        Buscar<Button>("ExitButton").clicked += () => Application.Quit();
    }

    // ---------- Abrir e fechar o painel ----------
    void ConfigurarOpcoes()
    {
        settingsPanel = Buscar<VisualElement>("ConfigPanel");
        settingsPanel.style.display = DisplayStyle.None;

        Buscar<Button>("ConfigButton").clicked += () => MostrarOpcoes(true);
        Buscar<Button>("VoltarButton").clicked += () => MostrarOpcoes(false);
    }

    void MostrarOpcoes(bool mostrar)
    {
        menuOptions.style.display = mostrar ? DisplayStyle.None : DisplayStyle.Flex;
        settingsPanel.style.display = mostrar ? DisplayStyle.Flex : DisplayStyle.None;
        if (mostrar) MostrarAba("Geral");
    }

    // ---------- Abas ----------
    void ConfigurarAbas()
    {
        abaGeral = Buscar<VisualElement>("GeralTab");
        abaVideo = Buscar<VisualElement>("VideoTab");
        abaControles = Buscar<VisualElement>("ControlsTab");
        abaAudio = Buscar<VisualElement>("AudioTab");
        abaAcessibilidade = Buscar<VisualElement>("AccessTab");

        Buscar<Button>("GeralTabButton").clicked += () => MostrarAba("Geral");
        Buscar<Button>("VideoTabButton").clicked += () => MostrarAba("Video");
        Buscar<Button>("ControlsTabButton").clicked += () => MostrarAba("Controles");
        Buscar<Button>("AudioTabButton").clicked += () => MostrarAba("Audio");
        Buscar<Button>("AccessTabButton").clicked += () => MostrarAba("Acessibilidade");

        MostrarAba("Geral");
    }

    void MostrarAba(string aba)
    {
        // primeiro esconde todas
        abaGeral.style.display = DisplayStyle.None;
        abaVideo.style.display = DisplayStyle.None;
        abaControles.style.display = DisplayStyle.None;
        abaAudio.style.display = DisplayStyle.None;
        abaAcessibilidade.style.display = DisplayStyle.None;

        // depois mostra só a escolhida
        switch (aba)
        {
            case "Geral": abaGeral.style.display = DisplayStyle.Flex; break;
            case "Video": abaVideo.style.display = DisplayStyle.Flex; break;
            case "Controles": abaControles.style.display = DisplayStyle.Flex; break;
            case "Audio": abaAudio.style.display = DisplayStyle.Flex; break;
            case "Acessibilidade": abaAcessibilidade.style.display = DisplayStyle.Flex; break;
            default: Debug.LogWarning("Aba desconhecida: " + aba); break;
        }
    }

    // ---------- Geral ----------
    void ConfigurarGeral()
    {
        Buscar<Button>("ResetHighScoreButton").clicked += () => PlayerPrefs.DeleteKey("HighScore");
    }

    // ---------- Vídeo ----------
    void ConfigurarVideo()
    {
        var modo = Buscar<DropdownField>("ModeDropdown");
        modo.choices = new List<string> { "Janela", "Tela cheia", "Janela sem bordas" };
        modo.index = PlayerPrefs.GetInt("ModoTela", 1);

        var resolucao = Buscar<DropdownField>("ResolutionDropdown");
        var nomes = new List<string>();
        foreach (var r in Screen.resolutions)
        {
            var tamanho = new Vector2Int(r.width, r.height);
            if (resolucoes.Contains(tamanho)) continue; // ignora repetidas
            resolucoes.Add(tamanho);
            nomes.Add(r.width + " x " + r.height);
        }
        resolucao.choices = nomes;
        resolucao.index = Mathf.Clamp(PlayerPrefs.GetInt("ResolucaoIndex", resolucoes.Count - 1), 0, resolucoes.Count - 1);

        modo.RegisterValueChangedCallback(_ => AplicarVideo(modo.index, resolucao.index));
        resolucao.RegisterValueChangedCallback(_ => AplicarVideo(modo.index, resolucao.index));
    }

    void AplicarVideo(int modo, int indiceResolucao)
    {
        if (resolucoes.Count == 0) return;

        PlayerPrefs.SetInt("ModoTela", modo);
        PlayerPrefs.SetInt("ResolucaoIndex", indiceResolucao);

        FullScreenMode tipo;
        switch (modo)
        {
            case 0: tipo = FullScreenMode.Windowed; break;
            case 1: tipo = FullScreenMode.ExclusiveFullScreen; break;
            default: tipo = FullScreenMode.FullScreenWindow; break;
        }

        var r = resolucoes[indiceResolucao];
        Screen.SetResolution(r.x, r.y, tipo);
    }

    // ---------- Controles ----------
    void ConfigurarControles()
    {
        var controles = Buscar<DropdownField>("ControlsDropdown");
        controles.choices = new List<string> { "Mouse", "WASD" };
        controles.index = PlayerPrefs.GetInt("Controles", 0);
        controles.RegisterValueChangedCallback(_ => PlayerPrefs.SetInt("Controles", controles.index));
    }

    // ---------- Áudio ----------
    void ConfigurarAudio()
    {
        var slider = Buscar<Slider>("VolumeSlider");
        float salvo = PlayerPrefs.GetFloat("Volume", 1f);
        slider.value = salvo * slider.highValue;
        AudioListener.volume = salvo;

        slider.RegisterValueChangedCallback(evt =>
        {
            float volume = evt.newValue / slider.highValue;
            AudioListener.volume = volume;
            PlayerPrefs.SetFloat("Volume", volume);
        });
    }

    // ---------- Acessibilidade ----------
    void ConfigurarAcessibilidade()
    {
        var reduzir = Buscar<Toggle>("ReduceEffectsToggle");
        reduzir.value = PlayerPrefs.GetInt("ReduzirEfeitos", 0) == 1;
        reduzir.RegisterValueChangedCallback(evt =>
            PlayerPrefs.SetInt("ReduzirEfeitos", evt.newValue ? 1 : 0));
    }

    // ---------- Utilitário ----------
    T Buscar<T>(string nome) where T : VisualElement
    {
        var elemento = root.Q<T>(nome);
        if (elemento == null) Debug.LogError("Elemento não encontrado no UXML: " + nome);
        return elemento;
    }
}