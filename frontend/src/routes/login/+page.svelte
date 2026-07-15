<script lang="ts">
	import { enhance } from '$app/forms';
	import Button from '$lib/components/ui/button/button.svelte';

	import * as Card from '$lib/components/ui/card/index.js';
	import { Input } from '$lib/components/ui/input/index.js';
	import { Label } from '$lib/components/ui/label/index.js';

	import { User, Key } from '@lucide/svelte/icons';

	function handleSubmit() {
		// Aquí puedes manejar la lógica de autenticación
		console.log('Iniciando sesión con:');
	}
</script>

<main
	class="min-h-screen w-full flex items-center justify-end bg-gradient-to-br from-[#891547] to-[#c26444] p-4 md:p-12 relative overflow-hidden font-sans"
>
	<div
		class="absolute inset-0 opacity-15 bg-cover bg-center pointer-events-none"
		style="background-image: url('escuelaBg.png');"
	></div>

	<div class="w-full max-w-6xl mx-auto grid grid-cols-1 lg:grid-cols-12 gap-8 items-center z-10">
		<div class="lg:col-span-6 text-white space-y-8 flex flex-col justify-center">
			<div class="flex items-center space-x-6">
				<div class="border-r border-white/30 pr-6 h-16 flex items-center">
					<img
						src="gobSonora.svg"
						alt="Gobierno de Sonora"
						class="h-12 object-contain brightness-0 invert"
					/>
				</div>
				<div class="text-xs uppercase tracking-wider opacity-90 leading-tight">
					<span class="font-bold block">Escuela Secundaria Técnica No. 56</span>
					<span class="block">CCT 26DST0056s</span>
					<span class="font-medium block">Prof. José Luis Osuna Villa</span>
				</div>
				<div class="flex items-center space-x-3">
					<img
						src="tec56.svg"
						alt="Escuela Secundaria 56"
						class="h-14 object-contain brightness-0 invert"
					/>
				</div>
			</div>

			<h1 class="text-3xl md:text-4xl font-bold tracking-wide leading-tight max-w-xl">
				Sistema de Digitalización de Incidencias y Expedientes para la Nueva Escuela
			</h1>
		</div>

		<div class="lg:col-span-6 flex justify-center lg:justify-end">
			<form method="POST" use:enhance class="w-full max-w-md">
				<Card.Root
					size="default"
					class="w-full max-w-md bg-white backdrop-blur-md border border-gray-200 rounded-2xl shadow-lg p-6 md:p-8 transition-all justify-center"
				>
					<Card.Header>
						<Card.Title class="text-xl font-bold text-primary mb-2 text-center">
							Bienvenido a su sitio
						</Card.Title>
						<Card.Description
							class="text-xs text-gray-500 max-w-xs mx-auto mb-8 leading-relaxed text-center"
						>
							Para tener acceso a este sistema tiene que ser registrado en el proyecto
							<b>SIDIENE</b> por su administrador.
						</Card.Description>
					</Card.Header>
					<Card.Content class="mb-8">
						<div class="flex items-center space-x-2">
							<User size={24} class="text-primary line-clamp-0" />
							<div class="mb-2 flex-1">
								<Label class="text-xs mb-2" for="user">Correo electrónico o teléfono</Label>
								<Input id="user" placeholder="Correo electrónico o teléfono" class="max-w-xs" />
							</div>
						</div>

						<div class="flex items-center space-x-2 mt-4 mb-4">
							<Key size={24} class="text-primary line-clamp-0" />
							<div class="mb-2 flex-1">
								<Label class="text-xs mb-2" for="password">Contraseña</Label>
								<Input id="password" type="password" placeholder="Contraseña" class="max-w-xs" />
							</div>
						</div>
						<div>
							<a href="#forgot" class="text-xs text-secondary hover:underline">
								¿Olvidaste tu contraseña?
							</a>
						</div>
					</Card.Content>
					<Card.Footer class="flex flex-col items-center">
						<Button type="submit" href="/dashboard">
							Iniciar sesión
						</Button>

						<p class="text-xs">
							<span class="text-[10px] text-gray-400 mt-4 block"> Versión 1.2026.04.27 </span>
						</p>
					</Card.Footer>
				</Card.Root>
			</form>
		</div>
	</div>
</main>
