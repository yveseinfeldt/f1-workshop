<script lang="ts">
  export let lapTimes: any[] = [];

  function formatTime(milliseconds: number): string {
    const minutes = Math.floor(milliseconds / 60000);
    const seconds = ((milliseconds % 60000) / 1000).toFixed(3);
    return `${minutes}:${seconds.padStart(6, '0')}`;
  }

  function getColorForPosition(position: number): string {
    const colors = [
      '#ffd700', // Gold for 1st
      '#c0c0c0', // Silver for 2nd
      '#cd7f32', // Bronze for 3rd
      '#74c0fc', // Light blue for others
    ];
    return colors[Math.min(position - 1, 3)] || '#74c0fc';
  }
</script>

<div class="lap-times">
  {#each lapTimes as lapTime, index}
    <div class="lap-time-item" style="--position-color: {getColorForPosition(index + 1)}">
      <div class="position">
        {index + 1}
      </div>
      <div class="driver-info">
        <div class="driver-name">{lapTime.driverName}</div>
        <div class="team-name">{lapTime.team}</div>
      </div>
      <div class="time">
        {formatTime(lapTime.lapTime)}
      </div>
      <div class="session">
        {lapTime.session}
      </div>
    </div>
  {:else}
    <p class="no-data">No lap times available</p>
  {/each}
</div>

<style>
  .lap-times {
    display: flex;
    flex-direction: column;
    gap: 0.8rem;
  }

  .lap-time-item {
    display: grid;
    grid-template-columns: auto 1fr auto auto;
    gap: 1rem;
    align-items: center;
    background: rgba(255, 255, 255, 0.05);
    border: 1px solid rgba(255, 255, 255, 0.1);
    border-left: 4px solid var(--position-color);
    border-radius: 8px;
    padding: 1rem;
    transition: transform 0.2s ease, background-color 0.2s ease;
  }

  .lap-time-item:hover {
    transform: translateX(4px);
    background: rgba(255, 255, 255, 0.08);
  }

  .position {
    background: var(--position-color);
    color: #1a1a1a;
    width: 2rem;
    height: 2rem;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: bold;
    font-size: 0.9rem;
  }

  .driver-info {
    min-width: 0;
  }

  .driver-name {
    font-weight: 600;
    font-size: 1rem;
    color: white;
  }

  .team-name {
    font-size: 0.8rem;
    opacity: 0.7;
    margin-top: 0.2rem;
  }

  .time {
    font-family: 'Monaco', 'Menlo', monospace;
    font-size: 1.1rem;
    font-weight: 600;
    color: #feca57;
  }

  .session {
    background: rgba(116, 192, 252, 0.2);
    color: #74c0fc;
    padding: 0.3rem 0.6rem;
    border-radius: 12px;
    font-size: 0.8rem;
    font-weight: 500;
    white-space: nowrap;
  }

  .no-data {
    text-align: center;
    opacity: 0.6;
    padding: 2rem;
  }

  @media (max-width: 640px) {
    .lap-time-item {
      grid-template-columns: auto 1fr;
      gap: 0.8rem;
    }

    .time {
      grid-column: 1 / 3;
      text-align: center;
      margin-top: 0.5rem;
    }

    .session {
      grid-column: 1 / 3;
      text-align: center;
    }
  }
</style>