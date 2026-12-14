"""Fail closed. Validates structure and traceability, not truth of human attestations."""
import json, os, pathlib, re, subprocess, sys
from datetime import date
errors=[]
def require(ok,msg):
    if not ok: errors.append(msg)
def evidence(e):
    return isinstance(e,dict) and isinstance(e.get("url"),str) and e["url"].startswith("https://") and bool(e.get("actual")) and e.get("tested_commit")==sha
sha=os.environ["TESTED_SHA"]
require(subprocess.check_output(["git","rev-parse","HEAD"],text=True).strip()==sha,"Checkout differs from tested SHA")
jobs=json.loads(os.environ["JOB_RESULTS"])
for name in ("backend","frontend","http","android"):
    require(jobs.get(name,{}).get("result")=="success",name+" workflow did not succeed")
p=pathlib.Path(sys.argv[1])
try: data=json.loads(p.read_text())
except (OSError,ValueError): data={};errors.append("Certification evidence missing or unreadable")
require(data.get("approved_commit")==sha,"Independent reviewed evidence does not match tested commit")
require(data.get("phase2")=="CERTIFIED COMPLETE" and data.get("phase3")=="CERTIFIED COMPLETE","Phase acceptance incomplete")
cases=data.get("cases",[])
require(isinstance(cases,list) and sorted(c.get("id","") for c in cases)==[f"T{i:02}" for i in range(1,85)],"Original 84-case IDs incomplete or duplicated")
for c in cases:
    for scope in ("isolated","production"):
        require(c.get(scope+"_status")=="PASS" and evidence(c.get(scope+"_evidence")),c.get("id","?")+" "+scope+" missing same-commit evidence")
security=data.get("security_findings",{})
require(security.get("full_review_complete") is True and security.get("open_release_blockers")==[],"Security review incomplete or blockers remain")
db=data.get("database",{})
require(db.get("backup_verified") is True and db.get("production")=="PASS","Database backup/production verification missing")
deploy=data.get("deployment",{})
require(deploy.get("railway")==sha and deploy.get("vercel")==sha,"Production deployment revisions not verified against approved SHA")
review=data.get("manual_review",{})
require(review.get("status")=="PASS" and bool(review.get("evidence")) and all(evidence(e) for e in review.get("evidence",[])),"Independent manual evidence missing")
require(not data.get("external_gates"),"External gates remain open")
require(data.get("decision")=="CERTIFIED COMPLETE","Final decision not certified")
out=pathlib.Path("artifacts/certification");out.mkdir(parents=True,exist_ok=True)
(out/"gate.json").write_text(json.dumps({"tested_sha":sha,"job_results":{k:v.get("result") for k,v in jobs.items()},"status":"FAIL" if errors else "PASS","errors":errors},indent=2))
for error in errors: print(error)
sys.exit(1 if errors else 0)
