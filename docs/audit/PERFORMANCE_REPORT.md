# Performance audit

Actual static local HTTP baseline from run 49368371918, external CDN requests blocked:

| Engine | Renders | Median load ms | Max load ms | Median LCP ms (samples) | Max CLS | Median local encoded bytes |
|---|---:|---:|---:|---|---:|---:|
| Chromium | 810 | 33 | 331 | 40 (448) | 0.00712 | 260528 |
| Firefox | 270 | 35 | 356 | 40 (175) | 0 | 260528 |
| WebKit | 270 | 21 | 398 | not reported | 0 | 260660 |

Largest Chromium payload /campus-life/gallery: 686702 bytes. Slowest local Chromium load /academics/schools/sciences at 768px: 331ms. These lab values are not production Web Vitals. No Lighthouse, INP, real-user monitoring, before-after comparable production measurement, authenticated UI profiling or EXPLAIN audit was completed. No performance improvement claimed. Direct curl of public hosts failed local DNS resolution.
