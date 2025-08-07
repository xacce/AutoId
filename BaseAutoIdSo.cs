using System;
using UnityEngine;

namespace AutoId
{
    public abstract class BaseAutoIdSo : ScriptableObject
    {
        [SerializeField] private int id_s = -1;
        public abstract Type GetIdGroupType();
        public int id => id_s;
    }
}