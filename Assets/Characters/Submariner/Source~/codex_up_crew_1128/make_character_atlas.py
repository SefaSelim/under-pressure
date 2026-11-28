"""Painterly tiling surfaces for the submariner's existing 4 x 4 UV atlas."""
from pathlib import Path
import numpy as np
from PIL import Image

ROOT=Path(__file__).parent
SIDE=256
Y,X=np.mgrid[0:SIDE,0:SIDE]
LAYOUT=[
    ("Suit",(102,96,63),3,98),("Seam",(76,73,49),3,115),
    ("Canvas",(77,73,48),2,77),("Rubber",(35,36,34),3,120),
    ("Metal",(135,128,94),212,169),("Lens",(26,28,25),14,184),
    ("Red",(142,57,39),2,96),("Mask",(145,136,110),3,104),
    ("Sole",(43,41,34),2,81),("Stitch",(142,135,98),1,114),
    ("Lining",(58,59,43),2,80)]

def noise(rng,nx,ny=None,step=1):
    ny=nx if ny is None else ny
    values=rng.uniform(-1,1,(ny,nx))
    x=(X//step)*step*nx/SIDE
    y=(Y//step)*step*ny/SIDE
    ix=np.floor(x).astype(int);iy=np.floor(y).astype(int)
    fx=x-ix;fy=y-iy
    fx=fx*fx*(3-2*fx);fy=fy*fy*(3-2*fy)
    return ((values[iy,ix]*(1-fx)+values[iy,(ix+1)%nx]*fx)*(1-fy)+
            (values[(iy+1)%ny,ix]*(1-fx)+values[(iy+1)%ny,(ix+1)%nx]*fx)*fy)

def wax_field(rng,soft):
    # Deliberate broken diagonal pressure creases. Rounded shoulders to one side
    # of each valley still read at remote-player distance under ambient light.
    xx=(X//2)*2;yy=(Y//2)*2
    valley=np.zeros_like(X,dtype=float)
    glint=valley.copy()
    for i in range(26):
        x0,y0=rng.uniform(0,256,2)
        a=rng.choice([-1,1])*rng.uniform(.24,.86)
        dx=(xx-x0+128)%256-128;dy=(yy-y0+128)%256-128
        u=dx*np.cos(a)+dy*np.sin(a)
        v=-dx*np.sin(a)+dy*np.cos(a)
        blot=noise(rng,9,10,step=2)
        length=rng.uniform(12,34)
        width=rng.uniform(1.4,3.0)
        v=v+3*np.sin(u/16+.4*i)+blot*2.7
        edge=np.exp(-np.power(u/length,4))*(.7+.30*blot)
        valley+=edge*np.exp(-.5*(v/width)**2)
        glint+=edge*np.exp(-.5*((v-3.1)/(width*1.35))**2)
    return np.minimum(valley,1.4),np.minimum(glint,1.2)

def make_tile(key,rgb,metallic,smooth,seed):
    rng=np.random.default_rng(seed)
    soft=noise(rng,5,6,2);pig=noise(rng,12,10,3)
    flakes=noise(rng,41,32,2);grain=noise(rng,97,91,1)
    random=rng.normal(0,.85,(SIDE,SIDE))
    mix=.42*soft+.39*pig+.19*flakes
    # Thin rub-through and dirt on the low, oxidized, and polished areas.
    worn=np.clip((mix-.24)*1.9,0,.8)
    grime=np.clip((-.22-mix)*2.3,0,.9)
    mottling=soft*6.0+pig*5.2+flakes*3.7+grain*2.3+random*1.35
    value=mottling
    tint=np.zeros((SIDE,SIDE,3))
    metal_delta=np.zeros((SIDE,SIDE))
    gloss=soft*6+pig*5+flakes*3
    thread=.67*np.cos(2*np.pi*(X/4+.045*pig))+.33*np.cos(2*np.pi*(Y/3+.052*soft))
    if key in ("Suit","Seam","Lining","Red"):
        trench,edge=wax_field(rng,soft)
        amp={"Suit":1.,"Seam":.68,"Lining":.54,"Red":.56}[key]
        # Subdued olive dye gives way to tawny wax where the cloth catches and wears.
        # Quantising just the broad pigment makes the patina resolve into little facets.
        pigment=np.round((.58*soft+.42*pig)*10)/10
        cracked=np.clip((flakes+.46*grain-.79)*2.7,0,1)*worn
        value=amp*(pigment*15+flakes*5+grain*2.1+thread*2.9+random*1.5-
                   29*trench+23*edge+cracked*27)
        tint+=amp*(worn[:,:,None]*[27,20,8]-grime[:,:,None]*[23,21,13])
        gloss+=amp*(15*edge-22*trench+13*grain-20*grime+12*worn)
    elif key in ("Canvas","Stitch"):
        u=2*np.pi*X/5.3+.4*soft
        v=2*np.pi*Y/4+.4*pig
        hub=(1+np.sin(np.pi*X/5.3)*np.sin(np.pi*Y/4))/2
        weave=hub*np.cos(u)+(1-hub)*np.cos(v)
        w=.66 if key=="Stitch" else 1.
        value=w*(soft*8+pig*6+noise(rng,90,9)*3+weave*10+random*2)
        tint+=w*(worn[:,:,None]*[22,18,11]-grime[:,:,None]*[16,14,10])
        gloss+=8*weave-12*grime
    elif key in ("Rubber","Sole"):
        n=noise(rng,19,83)
        rubbed=np.clip((soft*.30+pig*.40+flakes*.30-.19)*2.,0,.75)
        fine=np.clip((n+.3*grain-.69)*3.,0,1)*rubbed
        value=soft*4.5+pig*4.9+flakes*3+grain*2+fine*22+random*1.15
        tint+=rubbed[:,:,None]*([15,13,8] if key=="Sole" else [9,11,10])
        gloss+=8*grain+9*n-21*rubbed+13*fine
    elif key=="Metal":
        oxide=np.clip((mix+.02)*1.9,0,.8)
        brush=noise(rng,8,100)+.26*noise(rng,14,191)
        nick=np.clip((brush+.20*grain-.80)*4.5,0,.95)
        value=mottling*.89+brush*5.5+nick*28
        tint-=oxide[:,:,None]*[36,34,21]
        metal_delta=-oxide*46+nick*12
        gloss+=brush*11-oxide*48+nick*15
    elif key=="Mask":
        # Tarnished moulded rubber is lighter, smoother and less varied than the suit.
        fade=np.clip((soft*.4+pig*.4+flakes*.2-.19)*1.4,0,.65)
        value=mottling*.93-6*grime
        tint+=fade[:,:,None]*[14,12,7]
        gloss+=8*grain-12*grime
    elif key=="Lens":
        optical=np.cos(2*np.pi*(Y/SIDE-.20))*.54+np.cos(2*np.pi*(X/SIDE-.30))*.19
        tint+=optical[:,:,None]*[2.6,4.,3.8]
        value=soft*.8+pig*.8+grain*.7
        gloss=soft*2+grain*.8
    albedo=np.uint8(np.clip(np.asarray(rgb)+tint+value[:,:,None]*[1,.97,.87],0,255).round())
    surface=np.zeros((SIDE,SIDE,4),np.uint8)
    surface[:,:,0]=np.clip(metallic+metal_delta,0,255).round().astype(np.uint8)
    surface[:,:,3]=np.clip(smooth+gloss,0,255).round().astype(np.uint8)
    return albedo,surface

def main():
    alb=np.full((1024,1024,3),[84,83,59],dtype=np.uint8)
    surf=np.full((1024,1024,4),[2,0,0,94],dtype=np.uint8)
    for i,(key,rgb,met,sm) in enumerate(LAYOUT):
        tile,mask=make_tile(key,rgb,met,sm,14217+i)
        x=(i%4)*SIDE;y=(3-i//4)*SIDE
        alb[y:y+SIDE,x:x+SIDE]=tile
        surf[y:y+SIDE,x:x+SIDE]=mask
        print(key,np.round(np.percentile(tile[:,:,1],[5,50,95]),1),np.round(np.percentile(mask[:,:,3],[5,50,95]),1))
    Image.fromarray(alb,'RGB').save(ROOT/'Character_01.png',compress_level=8)
    Image.fromarray(surf,'RGBA').save(ROOT/'Character_Surface.png',compress_level=8)
    assert np.array_equal(np.asarray(Image.open(ROOT/'Character_01.png')),alb)
    assert np.array_equal(np.asarray(Image.open(ROOT/'Character_Surface.png')),surf)
if __name__=='__main__':main()
