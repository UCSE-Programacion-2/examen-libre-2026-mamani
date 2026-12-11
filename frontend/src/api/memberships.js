import { request } from './http-client.js';

export function getActiveMembership() {
  return request('GET', '/api/memberships/active');
}
