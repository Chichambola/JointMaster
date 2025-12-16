using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Catapult : MonoBehaviour
{
    [SerializeField] private CatapultButtonsHandler _buttonsHandler;
    [SerializeField] private float _speed = 1f;
    [SerializeField] private SpringJoint _springJoint;
    [SerializeField] private float _initialSpringForce = 100f;
    [SerializeField] private ProjectileHandler _projectileHandler;

    private Coroutine _coroutine;
    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _springJoint.spring = _initialSpringForce;
        _buttonsHandler.ShootButtonClicked += StartAction;
        _buttonsHandler.ReleaseButtonClicked += StartAction;
    }

    private void OnDisable()
    {
        _buttonsHandler.ShootButtonClicked -= StartAction;
        _buttonsHandler.ReleaseButtonClicked -= StartAction;
    }

    private void StartAction(float value, bool isReleased = false)
    {
        _rigidbody.WakeUp();
        
        if(_coroutine != null)
            StopCoroutine(_coroutine);
        
        _buttonsHandler.ToggleButtons(false);
        
        _coroutine = StartCoroutine(MoveJoint(value, isReleased));
    }

    private IEnumerator MoveJoint(float targetValue, bool isReleased = false)
    {
        while (_springJoint.connectedAnchor.y != targetValue)
        {
            float tempAnchorPosition = _springJoint.connectedAnchor.y;
            
            tempAnchorPosition = Mathf.MoveTowards(tempAnchorPosition, targetValue, _speed);

            _springJoint.connectedAnchor = new Vector3(_springJoint.connectedAnchor.x, tempAnchorPosition, _springJoint.connectedAnchor.z);
            
            yield return null;
        }
        
        CanReleaseProjectile(isReleased);
        
        _buttonsHandler.ToggleButtons(true);
    }

    private void CanReleaseProjectile(bool value)
    {
        if (value)
            _projectileHandler.ResetCharacteristics();
    }
}
