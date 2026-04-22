# Next steps for Noonly

`signalos-net init` has written the governance tree and the supply-chain files. To produce the actual `src/` projects run:

```
abp new Noonly -t app --theme leptonx-lite --dbms SqlServer --separated-auth-server --mobile none --ui angular
```

Then:

1. Move the generated `src/` folder in next to this `.signalos/` tree (do not overwrite `Directory.Packages.props` — keep the one this init wrote).
2. Delete any `*.Analyzers` references the template produced; add the five SignalOS.NET analyzer packages instead (already pinned in `Directory.Packages.props`).
3. Add an EF Core migration for your first DbContext. Append a row to `SignalOS.Migrations.Manifest.txt` so SOSN005 stays green.
4. Angular 19 console is expected under ./angular. The six canonical routes (dashboard, beliefs, waves, tiers, hooks, observability) should be scaffolded inside it.
5. Fill in the TODOs inside `.signalos/CONSTITUTION.md` and `.signalos/BELIEF_MAP.md`. Then run:

   ```
   signalos validate-constitution --path .signalos/CONSTITUTION.md
   ```

   Copy the printed `computed sha256` into `.signalos/AMENDMENTS.md` under A0 `post_hash_sha256` and commit.
6. `docker compose up` to bring up the five canonical hosts on ports 44300 / 44310 / 44400 / 44301 / 4200.

Governance from this point onward is enforced by `.github/workflows/ci.yml`. Do not weaken that job.
