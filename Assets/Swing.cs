using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Swing : MonoBehaviour
{
    [SerializeField] private ButtonShoot _buttonShoot;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _buttonShoot.ShootButtonClicked += AddForce;
    }

    private void OnDisable()
    {
        _buttonShoot.ShootButtonClicked -= AddForce;
    }

    private void AddForce(float value)
    {
        Vector3 tempVector = new Vector3(_rigidbody.velocity.x, value, _rigidbody.velocity.z);
        
        _rigidbody.AddForce(tempVector, ForceMode.Impulse);
    }
}
