<script lang="ts">
  export let carSetups: any[] = [];
</script>

<div class="car-setups">
  {#each carSetups as setup}
    <div class="setup-card">
      <div class="setup-header">
        <h3>{setup.team}</h3>
        <span class="driver">{setup.driver}</span>
      </div>
      <div class="setup-details">
        <div class="detail-item">
          <span class="label">Front Wing:</span>
          <span class="value">{setup.frontWing}</span>
        </div>
        <div class="detail-item">
          <span class="label">Rear Wing:</span>
          <span class="value">{setup.rearWing}</span>
        </div>
        <div class="detail-item">
          <span class="label">Differential:</span>
          <span class="value">{setup.differential}</span>
        </div>
        <div class="detail-item">
          <span class="label">Suspension:</span>
          <span class="value">{setup.suspension}</span>
        </div>
      </div>
    </div>
  {:else}
    <p class="no-data">No car setups available</p>
  {/each}
</div>

<style>
  .car-setups {
    display: flex;
    flex-direction: column;
    gap: 1rem;
  }

  .setup-card {
    background: rgba(255, 255, 255, 0.05);
    border: 1px solid rgba(255, 255, 255, 0.1);
    border-radius: 12px;
    padding: 1.5rem;
    transition: transform 0.2s ease, box-shadow 0.2s ease;
  }

  .setup-card:hover {
    transform: translateY(-2px);
    box-shadow: 0 8px 25px rgba(0, 0, 0, 0.2);
  }

  .setup-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 1rem;
    padding-bottom: 0.5rem;
    border-bottom: 1px solid rgba(255, 255, 255, 0.1);
  }

  .setup-header h3 {
    margin: 0;
    color: #ff6b6b;
    font-size: 1.2rem;
  }

  .driver {
    background: linear-gradient(45deg, #feca57, #ff9ff3);
    padding: 0.3rem 0.8rem;
    border-radius: 20px;
    font-size: 0.9rem;
    font-weight: 600;
    color: #1a1a1a;
  }

  .setup-details {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 0.8rem;
  }

  .detail-item {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }

  .label {
    font-size: 0.9rem;
    opacity: 0.8;
  }

  .value {
    font-weight: 600;
    color: #74c0fc;
  }

  .no-data {
    text-align: center;
    opacity: 0.6;
    padding: 2rem;
  }
</style>