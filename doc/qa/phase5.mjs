// Phase 5 numerical experiment. Run with Node 22+ from the repository root.
// Analysis only. Never imported by Unity. See PHASE_5.md for limitations.
import assert from 'node:assert/strict'
const stats = { // HP ATK DEF SPD RES ACC
  V:[13500,1400,850,102,30,0], I:[18500,850,1400,94,30,0],
  N:[21000,800,1150,98,30,0], E:[15500,1000,1000,108,30,0],
  L:[8500,1150,650,101,20,10], C:[7500,900,550,106,30,40],
  W:[12000,650,1100,88,40,30], X:[17000,850,1250,96,60,50],
  O:[70000,1800,1100,95,50,40]
}
const gear = { // HP ATK DEF SPD RES ACC extra crit and crit damage
  V:[1250,150,125,0,0,0,20,20], I:[0,150,250,15,0,40,0,0],
  N:[2500,100,0,8,60,0,0,0], E:[0,250,100,0,40,60,0,0]
}
const living = team => team.filter(x=>x.hp>0)
const first = (team,score) => [...team].sort((a,b)=>score(a)-score(b))[0]
const fraction = x=>x.hp/x.max
const low = team=>first(team,fraction)
const atk = x=>x.a*(1+.5*!!x.fx.atk-.25*!!x.fx.weak+.1*!!x.phase)+x.ga
const def = x=>x.d*(1+.05*x.stacks+(x.fx.armor?.value||0)-.6*!!x.fx.shred)+x.gd
const speed = x=>x.s*(1-.15*!!x.fx.slow)+x.gs
const shield = x=>x.fx.shield?.value||0
const heal = (x,h)=>{if(x.hp>0)x.hp=Math.min(x.max,x.hp+Math.round(h*(x.fx.cut?.5:1)))}
function buff(x,key,time=2,value=1){
  const old=x.fx[key]
  if(!old||value>old.value)x.fx[key]={time,value}
  else if(old.value===value)old.time=Math.max(time,old.time)
}
function take(x,n){
  const absorb=Math.min(n,shield(x))
  if(absorb)x.fx.shield.value-=absorb
  x.hp=Math.max(0,x.hp-n+absorb)
}
function run(seed,{kit=false,guard=false,basic=false,carry=false,ward=8500,open=false,
                   patrol=1,bossHp=70000,early=6500,firstWave=patrol}={}){
  // Mulberry32. Separate from the C# random stream.
  function roll(p=1){
    let t=seed=(seed+0x6D2B79F5)|0
    t=Math.imul(t^t>>>15,t|1)
    t^=t+Math.imul(t^t>>>7,t|61)
    return ((t^t>>>14)>>>0)/4294967296*p
  }
  function unit(id,hpFactor=1){
    const [base,a,d,s,r,c]=stats[id]
    const h=id==='O'?bossHp:Math.round(base*hpFactor)
    const [gh,ga,gd,gs,gr,gc,cr,cd]=(kit&&gear[id])||Array(8).fill(0)
    return {id,a,d,s,ga,gd,gs,res:r+gr,acc:c+gc,crit:(id==='W'?10:15)+cr,cd:50+cd,
      hp:h+gh,max:h+gh,tm:0,turn:0,b:0,c:0,fx:{},stacks:0}
  }
  const team=Array.from('VINE',id=>unit(id)),[,tank]=team
  const result={turns:[],boss:0,tolls:0,broken:0,charged:0,phase2:0,broken2:0}
  for(const wave of ['LL','LCW','XLCL','O']){
    const enemies=Array.from(wave,id=>unit(id,wave==='LL'?firstWave:patrol)), all=team.concat(enemies)
    const boss=wave==='O'?enemies[0]:null
    for(const x of team){
      if(!carry){x.fx={}; x.tm=0}
      if(wave==='LL')x.tm=10
    }
    let count=0
    while(living(team).length&&living(enemies).length){
      assert(++count<=500,'turn limit')
      const pool=living(all)
      while(!pool.some(x=>x.tm>=100))for(const x of pool)x.tm+=speed(x)*.07
      const u=pool.sort((a,b)=>b.tm-a.tm||speed(b)-speed(a))[0]
      const hero=team.includes(u), friends=living(hero?team:enemies), foes=living(hero?enemies:team)
      const target=first(foes,x=>'CLWXO'.indexOf(x.id))
      const weak=low(friends)
      u.turn++; u.b--; u.c--
      if(u.fx.hot)heal(u,u.max*.075)
      if(u.id==='N')heal(low(friends),u.max*.05)
      function lands(x,p){
        return roll(100)<p && roll(100)>=Math.min(85,Math.max(0,x.res-u.acc*(u.fx.blind?.75:1)))
      }
      function deb(x,key,p,time=2){
        if(!x.hp||key==='force'&&x===boss||!lands(x,p))return
        buff(x,key,time)
        if(key==='force')x.fx.force={time,source:u}
      }
      function hit(x,power,noCrit=false){
        const crit=!noCrit&&roll(100)<u.crit
        let n=Math.round(power*(.15+.85*Math.exp(-def(x)/1500))*(crit?1+u.cd/100:1)*(.95+roll(.1)))
        if(x.fx.strong)n=Math.round(n*(1-x.fx.strong.value))
        const split=x.fx.cover&&tank.hp?Math.round(n*.25):0
        take(x,n-split)
        if(split)take(tank,split)
        if(!hero&&x!==tank&&tank.hp){
          stack=true
          if(crit&&x.hp&&roll()<.5)buff(x,'cover',1)
        }
        if(!x.hp&&u.id==='V')heal(u,u.max*.15)
        if(x.hp&&fraction(x)<.4&&x.id==='X'&&!x.once){
          x.once=true
          living(enemies).forEach(y=>buff(y,'strong',2,.15))
        }
        if(x===boss&&fraction(x)<.5)x.phase=true
      }
      let stack=false
      const forced=u.fx.force?.source
      const t=forced?.hp?forced:hero?target:low(foes)
      const only=!!forced?.hp||hero&&basic
      const charge=boss?.charging
      const area=(power,fn=()=>{},noCrit=false)=>foes.forEach(x=>{if(x.hp){hit(x,power,noCrit);fn(x)}})
      switch(u.id){
        case 'V':
          if(!only&&foes.length>1&&u.b<=0){u.b=3;area(2.8*atk(u))}
          else if(!only&&u.c<=0&&(!boss||guard||charge)){u.c=4;hit(t,4.5*atk(u)*(fraction(t)<.5?1.3:1))}
          else {hit(t,1.6*atk(u)); if(t.hp)hit(t,1.6*atk(u))}
          break
        case 'I':
          if(!only&&u.b<=0&&(!boss||guard&&charge)){u.b=4
            friends.forEach(x=>{buff(x,'armor',2,.6);buff(x,'strong',2,.25)})
            buff(weak,'shield',2,u.max*.2)
          }else if(!only&&!boss&&u.c<=0){u.c=4
            area(2*def(u),x=>{deb(x,'force',75,1);deb(x,'blind',100)})
            friends.forEach(x=>heal(x,x.max*.1))
          }else{hit(t,3*def(u));deb(t,'weak',u.fx.armor?60:40)}
          break
        case 'N':
          if(!only&&u.b<=0&&fraction(weak)<.55){u.b=3
            for(const k of ['slow','cut','weak','force'])delete weak.fx[k]
            heal(weak,u.max*.3)
          }else if(!only&&u.c<=0&&fraction(weak)<.8){u.c=5
            friends.forEach(x=>{heal(x,u.max*.15);buff(x,'hot')})
          }else hit(t,.15*u.max)
          break
        case 'E':
          if(!only&&u.b<=0&&(!open||u.c>0)){u.b=4;friends.forEach(x=>{x.tm+=15;buff(x,'atk')})}
          else if(!only&&u.c<=0){u.c=4;area(2.2*atk(u),x=>deb(x,'shred',75))}
          else{hit(t,2.8*atk(u));if(t.hp&&lands(t,50))t.tm=Math.max(0,t.tm-(boss?7.5:15))}
          break
        case 'L':
          if(!only&&u.b<=0&&fraction(t)<.5){u.b=3;hit(t,3.8*1.3*atk(u))}
          else hit(t,2.7*atk(u))
          break
        case 'C':
          if(!only&&u.b<=0&&fraction(weak)<.5){u.b=4;friends.forEach(x=>heal(x,.15*x.max))}
          else if(!only&&u.c<=0&&foes.length>1){u.c=4;area(1.6*atk(u),x=>deb(x,'cut',60))}
          else{const x=only?t:first(foes,y=>-atk(y));hit(x,2*atk(u));deb(x,'weak',40)}
          break
        case 'W':
          if(!only&&u.b<=0&&friends.length>1&&friends.every(x=>!x.fx.armor)){
            u.b=4;friends.forEach(x=>buff(x,'armor',2,.3))
          }else if(!only&&u.c<=0){u.c=3;const x=first(foes,y=>-atk(y));hit(x,2.5*def(u));deb(x,'force',75,1)}
          else hit(t,2.2*def(u))
          break
        case 'X':
          if(!only&&u.b<=0&&friends.length>1&&friends.some(x=>!x.fx.armor||!shield(x))){
            u.b=4;friends.forEach(x=>{buff(x,'armor',2,.3);buff(x,'shield',2,u.max*.1)})
          }else if(!only&&u.c<=0&&foes.length>1){u.c=4;area(1.8*def(u),x=>deb(x,'force',50,1))}
          else{const x=only?t:first(foes,y=>-speed(y));hit(x,2.5*def(u));deb(x,'slow',30)}
          break
        case 'O':
          result.boss++
          switch(u.turn%4){
            case 1: hit(t,3.2*atk(u));deb(t,'slow',40);break
            case 2: area(2.2*atk(u),x=>deb(x,'cut',60));break
            case 3: u.charging=true;u.late=!!u.phase;result.charged++;buff(u,'shield',2,u.late?ward:early);break
            case 0:
              assert(u.charging)
              result.tolls++
              if(u.late)result.phase2++
              if(!shield(u)){result.broken++;if(u.late)result.broken2++}
              area((shield(u)?4.5:1.5)*atk(u),undefined,true)
              u.charging=false;delete u.fx.shield
          }
      }
      if(stack&&tank.hp)tank.stacks=Math.min(5,tank.stacks+1)
      u.tm-=100
      for(const [key,e] of Object.entries(u.fx))if(--e.time<=0)delete u.fx[key]
      for(const x of all)if(x.fx.force&&!x.fx.force.source.hp)delete x.fx.force
    }
    result.turns.push(count)
    if(!living(team).length)break
  }
  return {...result,alive:living(team).length,total:result.turns.reduce((a,b)=>a+b)}
}
assert.deepEqual(run(125),run(125))
// Sensitivity scenarios only. The defaults above retain the approved values.
const trial={patrol:1.35,bossHp:82000,early:9000,ward:11500}
const scenarios=[{},{guard:true},{kit:true},{kit:true,guard:true},{kit:true,open:true},
  {kit:true,carry:true},{basic:true},{kit:true,basic:true},
  {kit:true,patrol:trial.patrol},{kit:true,bossHp:trial.bossHp},
  {kit:true,early:trial.early,ward:trial.ward},trial,{...trial,guard:true},
  {...trial,kit:true},{...trial,kit:true,guard:true},{...trial,kit:true,basic:true},
  {...trial,firstWave:1.75,kit:true},{...trial,firstWave:1.75}]
for(const options of scenarios){
  const runs=Array.from({length:1000},(_,i)=>run(i+1,options))
  const wins=runs.filter(x=>x.alive)
  const sum=k=>runs.reduce((a,x)=>a+x[k],0)
  const mean=f=>+(wins.reduce((a,x)=>a+f(x),0)/wins.length).toFixed(2)
  const inRange=(f,l,h)=>wins.filter(x=>f(x)>=l&&f(x)<=h).length
  assert(runs.every(x=>x.tolls===Math.floor(x.boss/4)&&x.broken<=x.tolls))
  console.log(JSON.stringify({options,wins:wins.length,all:wins.filter(x=>x.alive===4).length,
    waves:[0,1,2,3].map(i=>mean(x=>x.turns[i])),total:mean(x=>x.total),
    pace:inRange(x=>x.total,80,140),bossPace:inRange(x=>x.turns[3],30,55),
    bossActions:mean(x=>x.boss),tolls:sum('tolls'),broken:sum('broken'),late:sum('phase2'),lateBreak:sum('broken2')}))
}

