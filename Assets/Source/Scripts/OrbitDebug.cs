using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class OrbitDebug : MonoBehaviour
{
    private int m_steps = 1000;

    private const float k_gravityConstant = 667.4f;

    [SerializeField] private bool m_relativeToBody;

    [SerializeField] private Attractor m_centralAttractor;

    private void Update()
    {
        DrawOrbits();
    }

    void DrawOrbits()
    {
        Attractor[] attractors = FindObjectsOfType<Attractor>();
        var virtualAttractors = new VirtualAttractor[attractors.Length];
        var drawPoints = new Vector2[attractors.Length][];
        int referenceFrameIndex = 0;
        Vector2 referenceBodyInitialPosition = Vector2.zero;

        for (int i = 0; i < virtualAttractors.Length; i++)
        {
            virtualAttractors[i] = new VirtualAttractor(attractors[i]);
            drawPoints[i] = new Vector2[m_steps];

            if (attractors[i] == m_centralAttractor && m_relativeToBody)
            {
                referenceFrameIndex = i;
                referenceBodyInitialPosition = virtualAttractors[i].position;
            }
        }

        for (int step = 0; step < m_steps; step++)
        {
            Vector2 referenceBodyPosition = (m_relativeToBody) ? virtualAttractors[referenceFrameIndex].position : Vector2.zero;

            for (int i = 0; i < virtualAttractors.Length; i++)
            {
                virtualAttractors[i].velocity += CalculateAcceleration(i, virtualAttractors) * Time.fixedDeltaTime;
            }

            for (int i = 0; i < virtualAttractors.Length; i++)
            {
                Vector2 newPosition = virtualAttractors[i].position + virtualAttractors[i].velocity * Time.fixedDeltaTime;
                virtualAttractors[i].position = newPosition;

                if (m_relativeToBody)
                {
                    var referenceFrameOffset = referenceBodyPosition - referenceBodyInitialPosition;
                    newPosition -= referenceFrameOffset;
                }

                if (m_relativeToBody && i == referenceFrameIndex)
                {
                    newPosition = referenceBodyInitialPosition;
                }

                drawPoints[i][step] = newPosition;
            }
        }

        for (int bodyIndex = 0; bodyIndex < virtualAttractors.Length; bodyIndex++)
        {
            for (int i = 0; i < drawPoints[bodyIndex].Length - 1; i++)
            {
                Debug.DrawLine(drawPoints[bodyIndex][i], drawPoints[bodyIndex][i + 1], Color.grey);
            }
        }
    }

    Vector3 CalculateAcceleration(int i, VirtualAttractor[] virtualAttractors)
    {
        Vector2 acceleration = Vector2.zero;

        for (int j = 0; j < virtualAttractors.Length; j++)
        {
            if (i == j)
            {
                continue;
            }

            Vector2 forceDirection = (virtualAttractors[j].position - virtualAttractors[i].position).normalized;
            float distance = (virtualAttractors[j].position - virtualAttractors[i].position).sqrMagnitude;
            acceleration += forceDirection * k_gravityConstant * virtualAttractors[j].mass / distance;
        }

        return acceleration;
    }

    class VirtualAttractor
    {
        public Vector3 position;
        public Vector3 velocity;
        public float mass;

        public VirtualAttractor(Attractor attractor)
        {
            position = attractor.transform.position;
            velocity = attractor.m_initialVelocity;
            mass = attractor.mass;
        }
    }
}
