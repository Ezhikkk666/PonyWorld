using System.Collections.Generic;
using UnityEngine;

public class PonyShowcase : MonoBehaviour
{
    [SerializeField] private PonyDisplay _displayPrefab;
    [SerializeField] private Transform _container;

    private readonly Dictionary<string, PonyDisplay> _displays = new();

    private void Start()
    {
        if (PonyManager.Instance == null)
            return;

        PonyManager.Instance.OnPonyStateChanged += HandlePonyStateChanged;
        BuildFromState();
    }

    private void OnDestroy()
    {
        if (PonyManager.Instance != null)
            PonyManager.Instance.OnPonyStateChanged -= HandlePonyStateChanged;
    }

    private void BuildFromState()
    {
        foreach (var pony in PonyManager.Instance.AllPonies)
        {
            var state = PonyManager.Instance.GetState(pony.Id);
            if (state == null || state.Level <= 0)
                continue;

            CreateDisplay(pony, state.Level);
        }
    }

    private void CreateDisplay(PonyDefinition pony, int level)
    {
        var display = Instantiate(_displayPrefab, _container);
        display.Setup(pony, level);
        _displays.Add(pony.Id, display);
    }

    private void HandlePonyStateChanged(string id)
    {
        var state = PonyManager.Instance.GetState(id);
        if (state == null)
            return;

        if (_displays.TryGetValue(id, out var display))
        {
            display.SetLevel(state.Level);
            return;
        }

        var pony = PonyManager.Instance.GetDefinition(id);
        if (pony == null) return;
        CreateDisplay(pony, state.Level);
    }
}
