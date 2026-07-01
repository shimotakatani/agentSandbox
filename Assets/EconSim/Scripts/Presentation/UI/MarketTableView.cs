using System;
using System.Collections.Generic;
using EconSim.Domain;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Presentation.UI
{
    public sealed class MarketTableView : MonoBehaviour
    {
        public Transform RowsRoot;
        public MarketTableRowView RowPrefab;
        public float RefreshIntervalSeconds = 0.2f;

        private readonly Dictionary<ResourceType, MarketTableRowView> rowsByResource = new();
        private SimulationWorld world;
        private float elapsedSeconds;

        public void Initialize(SimulationWorld simulationWorld)
        {
            world = simulationWorld ?? throw new ArgumentNullException(nameof(simulationWorld));

            ClearRows();

            if (RowsRoot == null || RowPrefab == null)
            {
                throw new InvalidOperationException("MarketTableView requires RowsRoot and RowPrefab.");
            }

            foreach (var row in world.Settlement.Market.Rows)
            {
                var rowView = Instantiate(RowPrefab, RowsRoot);
                rowView.name = $"{row.Resource}Row";
                rowView.Bind(row);
                rowsByResource[row.Resource] = rowView;
            }
        }

        public void Refresh()
        {
            foreach (var rowView in rowsByResource.Values)
            {
                rowView.Refresh();
            }
        }

        private void Update()
        {
            if (world == null || rowsByResource.Count == 0)
            {
                return;
            }

            elapsedSeconds += Time.deltaTime;
            if (elapsedSeconds < RefreshIntervalSeconds)
            {
                return;
            }

            elapsedSeconds = 0f;
            Refresh();
        }

        private void ClearRows()
        {
            rowsByResource.Clear();

            if (RowsRoot == null)
            {
                return;
            }

            for (var i = RowsRoot.childCount - 1; i >= 0; i--)
            {
                var child = RowsRoot.GetChild(i);
                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }
    }
}
