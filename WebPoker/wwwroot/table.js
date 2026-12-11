const $ = id => document.getElementById(id);
let state, sending = false, polling = false, last = '';
function node(tag, text, cls) {
    const e = document.createElement(tag);
    e.textContent = text;
    if (cls) e.className = cls;
    return e;
}
function card(code) {
    if (!code || code === '?') return node('div','','card ' + (code ? 'back' : 'slot'));
    const [rank,suit] = [...code];
    const face = node('div',rank === 'T' ? '10' : rank,'card' + ('♥♦'.includes(suit) ? ' red' : ''));
    face.append(node('span',suit));
    return face;
}
function seat(id, index) {
    const area = $(id), s = state.seats[index];
    area.classList.toggle('active', state.actor === index);
    const plate = node('div','','plate');
    plate.append(node('strong',s?.name || 'Open seat'));
    if (s) {
        const info = [s.stack + ' chips'];
        if (state.button === index) info.push('Dealer');
        if (s.bet) info.push('Bet ' + s.bet);
        if (s.ready) info.push('Ready');
        plate.append(node('small',info.join(' · ')));
    }
    const pocket = node('div','','pocket');
    if (s && state.stage !== 'Waiting')
        pocket.append(...(s.cards.length ? s.cards : ['?','?']).map(card));
    area.replaceChildren(...(id === 'near' ? [pocket,plate] : [plate,pocket]));
}
function button(label,action,primary=false, amount) {
    const b=node('button',label,primary ? 'primary' : '');
    b.onclick=()=>request(action,amount?.());
    $('moves').append(b);
}
function draw(s) {
    state=s;
    const near=s.mine < 0 ? 0 : s.mine;
    seat('near',near); seat('far',1-near);
    $('stage').textContent=s.stage==='PreFlop'?'Pre-flop':s.stage;
    $('hand').textContent='HAND '+String(s.hand).padStart(2,'0');
    $('pot').textContent=s.pot;
    const key=s.hand+':'+s.board.join();
    if (last!==key) {
        const row=$('board');
        for(let i=0;i<5;i++){
            const code=s.board[i] || '';
            const old=row.children[i];
            if (old && old.dataset.code===code) continue;
            const face=card(code);face.dataset.code=code;
            if(old)old.replaceWith(face);else row.append(face);
        }
        last=key;
    }
    $('notice').textContent=s.turn ? 'Your turn · '+s.message : s.message;
    $('moves').replaceChildren();
    if (s.mine<0) {
        if(s.seats.length<2) button('Take a seat','join',true);
        return;
    }
    if (s.actor<0) {
        if(!s.seats[s.mine].ready)button('Ready to deal','ready',true);
        if(s.seats.length===1) button('Play house bot','practice');
    } else if (s.turn) {
        button('Fold','fold');
        button(s.call?'Call '+s.call:'Check',s.call?'call':'check',true);
        if(s.canRaise){
            const n=node('input','');n.type='number';n.min=s.minRaiseTo;n.max=s.maxRaiseTo;n.value=s.minRaiseTo;n.setAttribute('aria-label','Raise total');
            $('moves').append(n);button('Raise to','raise',false,()=>n.valueAsNumber);
        }
    }
    const leave=node('button','Leave seat');leave.onclick=()=>{if(s.actor<0 || confirm('Leave this hand and forfeit the pot?'))request('leave')};
    $('moves').append(leave);
}
async function request(action, amount=0) {
    if (sending || (!action && polling)) return;
    if (action) sending = true; else polling = true;
    try {
        const r=await fetch('/api/table',action ? {method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({action,amount,version:state.version})} : {cache:'no-store'});
        if(r.status===401 || r.status===403){location.replace('/?mode=login');return}
        if(!r.ok){throw new Error((await r.json()).error || 'Table unavailable.')}
        const next=await r.json();
        if(!state || state.version < next.version)draw(next);
        if(action)$('error').textContent='';
    } catch(e){$('error').textContent=e.message}
    finally { if (action) sending = false; else polling = false; }
}
$('screen').onclick=async()=>{try{if(document.fullscreenElement)await document.exitFullscreen();else await document.documentElement.requestFullscreen()}catch{$('error').textContent='Full screen is unavailable in this browser.'}};
document.addEventListener('fullscreenchange',()=>$('screen').textContent=document.fullscreenElement?'Exit full screen':'Full screen');
request();setInterval(()=>{if(!document.hidden)request()},1200);
