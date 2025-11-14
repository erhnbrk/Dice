using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Gameplay.Common_Components;
using Game.Scripts.Gameplay.Minimap;
using TMPro;
using UnityEngine;

public class MinimapLocation : MonoBehaviour
{
    [SerializeField] private List<MinimapLocation> linkedLocations;
    [SerializeField] private Transform lineRendererParent;
    [SerializeField] private Vector2 highlightedScale;
    [SerializeField] public LocationType locationType;
    private Transform model;

    
    private void OnValidate()
    {
        DrawConnections();
    }

    private void Awake()
    {
        model = transform.GetChild(1);

        GetComponentInChildren<TextMeshProUGUI>().text = locationType.ToString();
    }

    private void Start()
    {
        MinimapManager.Instance.RegisterMinimapLocation(this);
    }

    private void DrawConnections()
    {
        var totalLineRendererCount = lineRendererParent.childCount;
        for (var i = 0; i < linkedLocations.Count; i++)
        {
            var location = linkedLocations[i];
            GameObject gameObj;

            if (i > totalLineRendererCount - 1)
            {
                gameObj = new GameObject("Line Renderer");
            }
            else
            {
                gameObj = lineRendererParent.GetChild(i).gameObject;
            }
            
            gameObj.transform.SetParent(lineRendererParent);
            var lineRenderer = gameObj.GetComponent<LineRenderer>();
            
            if(lineRenderer == null) 
                lineRenderer = gameObj.AddComponent<LineRenderer>();

            var selfPos = transform.position;
            selfPos.z = 0;
            
            var targetPos = location.transform.position;
            targetPos.z = 0;
            
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, selfPos);
            lineRenderer.SetPosition(1, targetPos);
            lineRenderer.textureMode = LineTextureMode.Tile;
            lineRenderer.textureScale = new Vector2(0.5f, 0.25f);
            lineRenderer.useWorldSpace = false;
            lineRenderer.sortingOrder = 1;
            lineRenderer.startWidth = 0.5f;
            lineRenderer.material = MinimapManager.Instance.LineRendererLineRendererMaterial;
        }
    }

    public void Select()
    {
        model.GetComponent<Scaler>().Scale(highlightedScale);
    }

    public void Deselect()
    {
        model.GetComponent<Scaler>().Scale(Vector2.one);

    }

    public bool HasLink(MinimapLocation location)
    {
        if (location == this) return false;
        return linkedLocations.Contains(location);
    }
}

public enum LocationType
{
    Enemy,
    Shop,
    Friendly
}
