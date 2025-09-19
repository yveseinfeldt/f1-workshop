<script lang="ts">
  import { onMount } from 'svelte';
  import CarSetupList from './lib/CarSetupList.svelte';
  import LapTimeChart from './lib/LapTimeChart.svelte';

  let carSetups = [];
  let lapTimes = [];
  let loading = true;
  let error = '';

  const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

  onMount(async () => {
    try {
      await Promise.all([
        fetchCarSetups(),
        fetchLapTimes()
      ]);
    } catch (err) {
      error = 'Failed to load data. Make sure the API is running.';
      console.error('Error loading data:', err);
    } finally {
      loading = false;
    }
  });

  async function fetchCarSetups() {
    const response = await fetch(`${API_BASE_URL}/carsetups`);
    if (!response.ok) throw new Error('Failed to fetch car setups');
    carSetups = await response.json();
  }

  async function fetchLapTimes() {
    const response = await fetch(`${API_BASE_URL}/laptimes`);
    if (!response.ok) throw new Error('Failed to fetch lap times');
    lapTimes = await response.json();
  }
</script>

<main>
  <header class="header">
    <h1>🏎️ F1 Car Setup Dashboard</h1>
    <p>Workshop Demo - Container & Kubernetes Learning</p>
  </header>

  {#if loading}
    <div class="loading">
      <div class="spinner"></div>
      <p>Loading F1 data...</p>
    </div>
  {:else if error}
    <div class="error">
      <p>{error}</p>
    </div>
  {:else}
    <div class="content">
      <div class="section">
        <h2>Car Setups</h2>
        <CarSetupList {carSetups} />
      </div>
      
      <div class="section">
        <h2>Recent Lap Times</h2>
        <LapTimeChart {lapTimes} />
      </div>
    </div>
  {/if}
</main>

<style>
  :global(body) {
    margin: 0;
    background: linear-gradient(135deg, #1e3c72 0%, #2a5298 100%);
    min-height: 100vh;
    font-family: 'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
  }

  main {
    padding: 2rem;
    max-width: 1200px;
    margin: 0 auto;
    color: white;
  }

  .header {
    text-align: center;
    margin-bottom: 3rem;
    background: rgba(255, 255, 255, 0.1);
    padding: 2rem;
    border-radius: 16px;
    backdrop-filter: blur(10px);
    border: 1px solid rgba(255, 255, 255, 0.2);
  }

  .header h1 {
    font-size: 3rem;
    margin: 0;
    background: linear-gradient(45deg, #ff6b6b, #feca57);
    -webkit-background-clip: text;
    -webkit-text-fill-color: transparent;
    background-clip: text;
  }

  .header p {
    margin: 0.5rem 0 0;
    opacity: 0.8;
    font-size: 1.1rem;
  }

  .loading {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 300px;
  }

  .spinner {
    width: 40px;
    height: 40px;
    border: 4px solid rgba(255, 255, 255, 0.3);
    border-radius: 50%;
    border-top-color: #feca57;
    animation: spin 1s ease-in-out infinite;
  }

  @keyframes spin {
    to {
      transform: rotate(360deg);
    }
  }

  .error {
    text-align: center;
    padding: 2rem;
    background: rgba(255, 107, 107, 0.1);
    border: 1px solid rgba(255, 107, 107, 0.3);
    border-radius: 12px;
    color: #ff6b6b;
  }

  .content {
    display: grid;
    gap: 2rem;
    grid-template-columns: 1fr;
  }

  @media (min-width: 768px) {
    .content {
      grid-template-columns: 1fr 1fr;
    }
  }

  .section {
    background: rgba(255, 255, 255, 0.1);
    padding: 2rem;
    border-radius: 16px;
    backdrop-filter: blur(10px);
    border: 1px solid rgba(255, 255, 255, 0.2);
  }

  .section h2 {
    margin: 0 0 1.5rem;
    color: #feca57;
    font-size: 1.5rem;
  }
</style>