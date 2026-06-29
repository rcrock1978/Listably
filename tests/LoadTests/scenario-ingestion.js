// k6 load test scaffold for SC-006: 100 concurrent agents
// Run: k6 run --vus 100 --duration 5m tests/LoadTests/scenario-ingestion.js

import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '1m', target: 50 },
    { duration: '3m', target: 100 },
    { duration: '1m', target: 0 },
  ],
  thresholds: {
    http_req_duration: ['p(95)<5000'],
    http_req_failed: ['rate<0.01'],
  },
};

const BASE_URL = __ENV.API_BASE_URL || 'http://localhost:5000';
const TOKEN = 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.demo-token';

export default function () {
  const payload = JSON.stringify({
    externalMlsId: `MLS-LOAD-${__VU}-${Date.now()}`,
    propertyData: {
      address: `${__VU} Load Test St`,
      city: 'LoadCity',
      state: 'LS',
      price: 300000 + __VU * 1000,
      bedrooms: 3,
      bathrooms: 2,
      squareFeet: 1800,
      yearBuilt: 2005,
    },
  });

  const res = http.post(`${BASE_URL}/api/v1/listings/import`, payload, {
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${TOKEN}`,
    },
  });

  check(res, {
    'status is 201': (r) => r.status === 201,
    'response time < 3s': (r) => r.timings.duration < 3000,
  });

  sleep(1);
}
