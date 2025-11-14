using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Data;
using TeamCrackin.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnfoldedDice : MonoBehaviour
{
    [Header("Fold Settings")]
    [SerializeField] private List<Transform> faces = new();
    [SerializeField] private List<MeshRenderer> icons = new();
    [SerializeField] private List<Entity> entities = new();
    [SerializeField] private List<Vector3> foldedRotations = new();
    [SerializeField] private AnimationCurve rotationCurve;

    [Header("Rotate Settings")] 
    [SerializeField] private Vector3 rotationSpeed;
    [SerializeField] private float mouseRotationSensitivity = 0.5f;
    [SerializeField] private UnitDatabase unitDatabase;
    private Vector3 currentRotationSpeed;

    private void Start()
    {
        unitDatabase = UnitDatabase.Instance;
        // Generate random entities
        currentRotationSpeed = Vector3.zero;
        for (int i = 0; i < faces.Count; i++)
        {
            var entity = unitDatabase.GetRandomPlayerUnit();
            entities.Add(entity);
        }
        
        SetFaces();
    }

    private void Update()
    {
        //HandleInput();
        transform.Rotate(currentRotationSpeed * Time.deltaTime);
    }


    [ContextMenu("Fold The Dice")]
    public void FoldTheDice()
    {
        for (int index = 0; index < faces.Count; index++)
        {
            var face = faces[index];
            var targetRot = Quaternion.Euler(foldedRotations[index]);

            StartCoroutine(RotateFace(face, targetRot));
        }
        StartCoroutine(RotateDice());
    }

    public void SetFaces()
    {
        for (int i = 0; i < entities.Count; i++)
        {
            var entity = entities[i];
            var icon = icons[i];

            var mat = icon.material;
            mat.SetTexture("_BaseMap", entity.sprite.texture);

        }
        
    }

    public List<Entity> GetEntities() => entities;
    private IEnumerator RotateFace(Transform face, Quaternion targetRot)
    {
        var duration = 1f;
        var timeElapsed = 0f;

        var startRot = face.transform.localRotation;

        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            var t = rotationCurve.Evaluate(timeElapsed / duration);
            face.transform.localRotation = Quaternion.Lerp(startRot, targetRot, t);
            yield return null;
        }
    }
    
    private IEnumerator RotateDice()
    {
        var duration = 1f;
        var timeElapsed = 0f;
        
        while (timeElapsed < duration)
        {
            timeElapsed += Time.deltaTime;
            var t = rotationCurve.Evaluate(timeElapsed / duration);
            currentRotationSpeed = Vector3.Lerp(Vector3.zero, rotationSpeed, t);
            yield return null;
        }
    }
}
