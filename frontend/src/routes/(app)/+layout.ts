import { redirect } from '@sveltejs/kit';
import { browser } from '$app/environment';
import { auth } from '../../lib/stores/auth.ts';

export function load({ url }) {
  if (browser && !auth.estaAutenticado()) {
    throw redirect(302, `/login?redirect=${encodeURIComponent(url.pathname + url.search)}`);
  }
  return {};
}