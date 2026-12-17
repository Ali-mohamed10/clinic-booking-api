from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timedelta, timezone
import json, os, time, urllib.request, urllib.error
base = os.environ.get("CLINIC_SMOKE_URL", "http://localhost:5080").rstrip("/")
def call(method, route, body=None, token=None):
    headers = {'Accept':'application/json'}
    if body is not None: headers['Content-Type'] = 'application/json'
    if token: headers['Authorization'] = 'Bearer ' + token
    request = urllib.request.Request(base + route, headers=headers, method=method, data=None if body is None else json.dumps(body).encode())
    try:
        with urllib.request.urlopen(request, timeout=12) as r:
            raw = r.read()
            return r.status, json.loads(raw) if raw else None
    except urllib.error.HTTPError as r:
        raw = r.read()
        return r.status, json.loads(raw) if raw else None
for attempt in range(30):
    try:
        if call('GET','/health')[0] == 200: break
    except (OSError, urllib.error.URLError): pass
    time.sleep(1)
else: raise RuntimeError('The API did not become healthy')
assert call('GET','/swagger/v1/swagger.json')[0] == 200
assert call('GET','/api/appointments')[0] == 401
status, login = call('POST','/api/auth/login',{'email':'patient@clinic.demo','password':'Patient@12345'})
assert status == 200, status
token = login['accessToken']
assert call('GET','/api/patients/me',token=token)[0] == 200
assert call('GET','/api/patients',token=token)[0] == 403
assert call('POST','/api/appointments',{},token)[0] == 400
status, doctors = call('GET','/api/doctors')
assert status == 200 and len(doctors) >= 1
future = datetime.now(timezone.utc).date() + timedelta(days=1)
while future.weekday() != 0: future += timedelta(days=1)
route = '/api/doctors/1/slots?date=' + future.isoformat()
status, slots = call('GET',route)
assert status == 200 and slots
start = slots[0]['startsAt']
booking = {'doctorId':1,'startsAt':start}
with ThreadPoolExecutor(max_workers=2) as pool:
    responses = list(pool.map(lambda _:call('POST','/api/appointments',booking,token), range(2)))
assert sorted([r[0] for r in responses]) == [201,409], [r[0] for r in responses]
created = next(r[1] for r in responses if r[0] == 201)
assert start not in {x['startsAt'] for x in call('GET',route)[1]}
cancel = f"/api/appointments/{created['id']}/cancel"
status, cancelled = call('PATCH',cancel,{'reason':'Smoke test'},token)
assert status == 200 and cancelled['status'] == 'Cancelled'
assert start in {x['startsAt'] for x in call('GET',route)[1]}
status, rebooked = call('POST','/api/appointments',booking,token)
assert status == 201 and rebooked['id'] != created['id']
assert call('PATCH', f"/api/appointments/{rebooked['id']}/cancel", {'reason':'Smoke test cleanup'}, token)[0] == 200
print('HTTP smoke passed: migration, Swagger, login, 401/403, model validation, availability, concurrent 201/409, cancellation and rebooking.')
