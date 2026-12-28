use std::fs;
use std::time::Instant;

use framegen_launcher_core::{Arch, Os, Platform, platform, release};

pub fn run(args: &[&str]) -> Result<(), String> {
    let [fixture, repo, stem, iterations] = args else {
        return Err("usage: cargo xtask parity-bench <release.json> <owner/repo> <stem> <iterations>".into());
    };
    let iterations = iterations.parse::<usize>().map_err(|_| "iterations must be a positive integer")?;
    if iterations == 0 {
        return Err("iterations must be a positive integer".into());
    }

    let json = fs::read_to_string(fixture).map_err(|error| format!("read {fixture}: {error}"))?;
    let platform = Platform { os: Os::Linux, arch: Arch::X64 };
    let kinds = platform.default_kinds();
    let start = Instant::now();
    let mut selected = None;

    for _ in 0..iterations {
        let parsed = release::parse_github_release(&json, repo)?;
        selected = platform::pick_asset(&parsed, &[stem], platform, kinds).map(|(asset, _)| asset.name.clone());
    }

    let name = selected.ok_or_else(|| "no native Linux asset selected".to_owned())?;
    println!("selected={name} iterations={iterations} elapsed_ms={:.3}", start.elapsed().as_secs_f64() * 1000.0);
    Ok(())
}
