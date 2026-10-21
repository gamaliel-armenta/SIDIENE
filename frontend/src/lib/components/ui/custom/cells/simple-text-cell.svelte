<script lang="ts">
  let {
    text,
    className = 'text-sm text-slate-700',
  }: { text: string; className?: string } = $props();
</script>

<span class={className}>{text}</span>