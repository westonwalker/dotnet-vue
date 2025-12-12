<script setup lang="ts">
import { ref, onMounted } from "vue";
import { WeatherForecastClient } from "../generated/api";
import { WeatherForecastDto } from "../generated/api";

const api = new WeatherForecastClient("");

const loading = ref(true);
const error = ref<string | null>(null);
const forecasts = ref<WeatherForecastDto[]>([]);

onMounted(async () => {
	try {
		forecasts.value = await api.get();
	} catch (e: any) {
		error.value = e?.message ?? String(e);
	} finally {
		loading.value = false;
	}
});
</script>

<template>
	<div>
		<div v-if="loading">Loading…</div>
		<div v-else-if="error">Error: {{ error }}</div>
		<div v-else>
			<div
				v-for="forecast in forecasts"
				:key="forecast.date?.toISOString()"
			>
				<div>{{ forecast.date }}</div>
				<div>{{ forecast.temperatureC }}</div>
				<div>{{ forecast.summary }}</div>
			</div>
		</div>
	</div>
</template>
