import adapter from '@sveltejs/adapter-auto'; // o adapter-node

/** @type {import('@sveltejs/kit').Config} */
const config = {
  kit: {
    adapter: adapter()
  }
};

export default config;